namespace Messenger.Groups;

using System;
using System.Collections.Generic;
using System.Linq;
using Messenger.Messages;
using Messenger.UI;
using Messenger.Users;

/// <summary>
/// Группа — агрегат (см. агрегаты.puml): сама хранит состав участников
/// и историю сообщений, ссылаясь на пользователей только по User (в
/// реальной системе — по UserId). Выступает «субъектом» в паттерне
/// «Наблюдатель»: рассылает notify() всем участникам при новом сообщении.
///
/// Открытые вопросы решены так: лимита числа участников нет (ПРАВ5 —
/// только запрет дублирования), новый участник видит историю только с
/// момента вступления (joinedAt у каждого участника).
/// </summary>
public class Group
{
    public int id;
    public string name;
    public User admin;
    private List<User> members = new();
    private Dictionary<int, int> joinedAt = new(); // userId -> unix timestamp вступления
    private List<GroupMessage> history = new();

    public Group(int id, string name, User admin, int now)
    {
        ConsolePanes.log($"Group.create(id={id}, name={name}, admin={admin.login})");
        this.id = id;
        this.name = name;
        this.admin = admin;
        members.Add(admin);
        joinedAt[admin.id] = now;
    }

    public bool isMember(User user)
    {
        return members.Any(m => m.id == user.id);
    }

    public List<User> getMembers()
    {
        return members;
    }

    /// <summary>ПРАВ7: добавлять участника может только администратор. ПРАВ5: не дважды.</summary>
    public void addMember(User actor, User user, int now)
    {
        ConsolePanes.log($"Group.addMember(actor={actor.login}, user={user.login})");
        if (actor.id != admin.id)
        {
            throw new InvalidOperationException("Добавлять участников может только администратор группы (ПРАВ7).");
        }
        if (isMember(user))
        {
            throw new InvalidOperationException($"{user.login} уже состоит в этой группе (ПРАВ5).");
        }

        members.Add(user);
        joinedAt[user.id] = now;
    }

    /// <summary>ПРАВ7: удалить участника может администратор. ПРАВ8: участник может выйти сам.</summary>
    public void removeMember(User actor, User user)
    {
        ConsolePanes.log($"Group.removeMember(actor={actor.login}, user={user.login})");
        bool selfLeave = actor.id == user.id;
        if (actor.id != admin.id && !selfLeave)
        {
            throw new InvalidOperationException("Удалить другого участника может только администратор (ПРАВ7).");
        }
        if (user.id == admin.id)
        {
            throw new InvalidOperationException("Администратор не может покинуть свою группу (запасной администратор не предусмотрен).");
        }
        if (!isMember(user))
        {
            throw new InvalidOperationException($"{user.login} не состоит в этой группе.");
        }

        members.Remove(user);
        joinedAt.Remove(user.id);
    }

    /// <summary>ПРАВ6: писать может только текущий участник.</summary>
    public GroupMessage sendMessage(User sender, string text, int nextMessageId, int now)
    {
        ConsolePanes.log($"Group.sendMessage(sender={sender.login}, group={name})");
        if (!isMember(sender))
        {
            throw new InvalidOperationException("Писать в группу может только её участник (ПРАВ6).");
        }

        GroupMessage message = new(nextMessageId, sender, this, text, now);
        history.Add(message);

        foreach (User member in members.Where(m => m.id != sender.id))
        {
            member.notify(message);
        }

        return message;
    }

    /// <summary>Видимая для viewer история — только с момента его вступления в группу.</summary>
    public List<GroupMessage> historyFor(User viewer)
    {
        if (!joinedAt.TryGetValue(viewer.id, out int since))
        {
            return new List<GroupMessage>();
        }
        return history.Where(m => m.timestamp >= since).ToList();
    }
}
