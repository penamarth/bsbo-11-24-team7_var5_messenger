namespace Messenger.Messages;

using System;
using System.Collections.Generic;
using System.Linq;
using Messenger.UI;
using Messenger.Users;

/// <summary>
/// Единое хранилище всех сообщений (личных, групповых и публикаций в
/// каналах) — см. «модель предметной области.md». Выдаёт сквозной
/// MessageId для всех трёх типов и отвечает за offline-доставку личных
/// сообщений (ПРАВ3): сообщение ждёт в статусе Sent до следующего входа
/// получателя, после чего помечается Delivered и получатель уведомляется.
/// </summary>
public class MessageRepository
{
    private List<Message> messages = new();
    private int lastId = 0;

    public int nextId()
    {
        return ++lastId;
    }

    public void add(Message message)
    {
        messages.Add(message);
    }

    public Message? findById(int id)
    {
        return messages.FirstOrDefault(m => m.id == id);
    }

    public PersonalMessage sendPersonalMessage(User sender, User receiver, string text, int now)
    {
        ConsolePanes.log($"MessageRepository.sendPersonalMessage(sender={sender.login}, receiver={receiver.login})");
        PersonalMessage message = new(nextId(), sender, receiver, text, now);
        messages.Add(message);
        return message;
    }

    /// <summary>ПРАВ4: отменить может только отправитель, и только пока не доставлено.</summary>
    public void cancelMessage(int messageId, User requester)
    {
        ConsolePanes.log($"MessageRepository.cancelMessage(messageId={messageId}, requester={requester.login})");
        Message? message = findById(messageId);
        if (message is not PersonalMessage personal)
        {
            throw new InvalidOperationException("Сообщение не найдено или не является личным.");
        }
        if (!personal.isSentBy(requester))
        {
            throw new InvalidOperationException("Отменить сообщение может только его отправитель (ПРАВ4).");
        }
        if (!personal.canBeCancelled())
        {
            throw new InvalidOperationException("Сообщение уже доставлено, отменить его нельзя (ПРАВ4).");
        }

        personal.status = MessageStatus.Cancelled;
    }

    /// <summary>
    /// ПРАВ3: вызывается при входе пользователя — доставляет все личные
    /// сообщения, накопившиеся, пока он был офлайн, и уведомляет о них.
    /// </summary>
    public List<PersonalMessage> deliverPendingFor(User user)
    {
        ConsolePanes.log($"MessageRepository.deliverPendingFor(user={user.login})");
        List<PersonalMessage> pending = messages
            .OfType<PersonalMessage>()
            .Where(m => m.receiver.id == user.id && m.status == MessageStatus.Sent)
            .ToList();

        foreach (PersonalMessage message in pending)
        {
            message.markDelivered();
            user.notify(message);
        }

        return pending;
    }

    public void markRead(int messageId, User viewer)
    {
        Message? message = findById(messageId);
        if (message is PersonalMessage personal && personal.receiver.id == viewer.id)
        {
            personal.markRead();
        }
    }

    /// <summary>Вся переписка между двумя пользователями, без ограничения по времени/объёму.</summary>
    public List<PersonalMessage> personalHistory(User userA, User userB)
    {
        return messages
            .OfType<PersonalMessage>()
            .Where(m =>
                (m.sender.id == userA.id && m.receiver.id == userB.id) ||
                (m.sender.id == userB.id && m.receiver.id == userA.id))
            .OrderBy(m => m.timestamp)
            .ToList();
    }
}
