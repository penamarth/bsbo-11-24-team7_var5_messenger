namespace Messenger.Channels;

using System.Collections.Generic;
using System.Linq;
using Messenger.UI;
using Messenger.Users;

public class ChannelRepository
{
    private List<Channel> channels = new();

    public Channel create(string name, User creator)
    {
        ConsolePanes.log($"ChannelRepository.create(name={name}, creator={creator.login})");
        int id = channels.Select(c => c.id).DefaultIfEmpty(0).Max() + 1;
        Channel channel = new(id, name, creator);
        channels.Add(channel);
        return channel;
    }

    public Channel? findById(int id)
    {
        return channels.FirstOrDefault(c => c.id == id);
    }

    public List<Channel> all()
    {
        return channels;
    }

    public List<Channel> subscribedBy(User user)
    {
        return channels.Where(c => c.isSubscriber(user)).ToList();
    }
}
