namespace Messenger.Messages;

using Messenger.Channels;
using Messenger.Users;

public class ChannelPost : Message
{
    public Channel channel;

    public ChannelPost(int id, User sender, Channel channel, string text, int timestamp)
        : base(id, sender, text, timestamp)
    {
        this.channel = channel;
        this.status = MessageStatus.Delivered; // рассылается сразу всем текущим подписчикам
    }

    public override string previewFor(User viewer)
    {
        return $"канал «{channel.name}»: новая публикация от {sender.login}: «{text}»";
    }
}
