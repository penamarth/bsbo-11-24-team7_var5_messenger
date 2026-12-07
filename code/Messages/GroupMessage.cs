namespace Messenger.Messages;

using Messenger.Groups;
using Messenger.Users;

public class GroupMessage : Message
{
    public Group group;

    public GroupMessage(int id, User sender, Group group, string text, int timestamp)
        : base(id, sender, text, timestamp)
    {
        this.group = group;
        this.status = MessageStatus.Delivered; // рассылается сразу всем текущим участникам
    }

    public override string previewFor(User viewer)
    {
        return $"группа «{group.name}», {sender.login}: «{text}»";
    }
}
