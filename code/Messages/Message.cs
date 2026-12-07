namespace Messenger.Messages;

using System;
using Messenger.Users;

public abstract class Message
{
    public int id;
    public User sender;
    public string text;
    public int timestamp;
    public MessageStatus status;

    protected Message(int id, User sender, string text, int timestamp)
    {
        this.id = id;
        this.sender = sender;
        this.text = text;
        this.timestamp = timestamp;
        this.status = MessageStatus.Sent;
    }

    public bool isSentBy(User user)
    {
        return sender.id == user.id;
    }

    public void markDelivered()
    {
        if (status == MessageStatus.Sent)
        {
            status = MessageStatus.Delivered;
        }
    }

    /// <summary>Текст уведомления, который увидит конкретный получатель (viewer).</summary>
    public abstract string previewFor(User viewer);
}
