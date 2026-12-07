namespace Messenger.Channels;

using System;
using System.Collections.Generic;
using System.Linq;
using Messenger.Messages;
using Messenger.UI;
using Messenger.Users;

/// <summary>
/// Канал — агрегат: администраторы (авторы) публикуют, подписчики читают
/// (ПРАВ10). Открытые вопросы решены так: список подписчиков не виден
/// никому, кроме самого факта подписки (наружу отдаётся только счётчик);
/// закрепление публикации наверху ленты не реализуется.
/// </summary>
public class Channel
{
    public int id;
    public string name;
    private List<User> admins = new();
    private List<User> subscribers = new();
    private List<ChannelPost> feed = new();

    public Channel(int id, string name, User creator)
    {
        ConsolePanes.log($"Channel.create(id={id}, name={name}, creator={creator.login})");
        this.id = id;
        this.name = name;
        admins.Add(creator);
    }

    public bool isSubscriber(User user)
    {
        return subscribers.Any(s => s.id == user.id);
    }

    public bool isAdmin(User user)
    {
        return admins.Any(a => a.id == user.id);
    }

    public int subscriberCount()
    {
        return subscribers.Count;
    }

    /// <summary>ПРАВ9: нельзя подписаться повторно, уже будучи подписчиком.</summary>
    public void subscribe(User user)
    {
        ConsolePanes.log($"Channel.subscribe(user={user.login}, channel={name})");
        if (isSubscriber(user))
        {
            throw new InvalidOperationException($"{user.login} уже подписан на этот канал (ПРАВ9).");
        }
        subscribers.Add(user);
    }

    /// <summary>ПРАВ11: подписчик отписывается сам, в любой момент.</summary>
    public void unsubscribe(User user)
    {
        ConsolePanes.log($"Channel.unsubscribe(user={user.login}, channel={name})");
        if (!isSubscriber(user))
        {
            throw new InvalidOperationException($"{user.login} не подписан на этот канал.");
        }
        subscribers.Remove(user);
    }

    /// <summary>ПРАВ10: публиковать может только администратор (автор) канала.</summary>
    public ChannelPost publish(User author, string text, int nextMessageId, int now)
    {
        ConsolePanes.log($"Channel.publish(author={author.login}, channel={name})");
        if (!isAdmin(author))
        {
            throw new InvalidOperationException("Публиковать в канале может только его администратор (ПРАВ10).");
        }

        ChannelPost post = new(nextMessageId, author, this, text, now);
        feed.Add(post);

        foreach (User subscriber in subscribers)
        {
            subscriber.notify(post);
        }

        return post;
    }

    public List<ChannelPost> getFeed()
    {
        return feed;
    }
}
