namespace Messenger.Messages;

using Messenger.Users;

public class PersonalMessage : Message
{
    public User receiver;

    public PersonalMessage(int id, User sender, User receiver, string text, int timestamp)
        : base(id, sender, text, timestamp)
    {
        this.receiver = receiver;
    }

    /// <summary>ПРАВ4: отменить можно, только пока сообщение ещё не доставлено.</summary>
    public bool canBeCancelled()
    {
        return status == MessageStatus.Sent;
    }

    public void markRead()
    {
        if (status == MessageStatus.Delivered)
        {
            status = MessageStatus.Read;
        }
    }

    public override string previewFor(User viewer)
    {
        return $"личное сообщение от {sender.login}: «{text}»";
    }
}
