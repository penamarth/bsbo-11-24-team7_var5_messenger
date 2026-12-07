namespace Messenger.Gui;

using Messenger.Channels;
using Messenger.Groups;
using Messenger.Messages;
using Messenger.Users;

/// <summary>
/// Общий контекст приложения для GUI-версии: репозитории и логический
/// «таймер» для меток времени/порядка событий, плюс демо-данные — в
/// точности то же самое, что в консольной версии
/// (Application/MessengerApp.cs), чтобы поведение и бизнес-правила не
/// расходились между интерфейсами. Сознательно не используется напрямую
/// консольным проектом, чтобы ни в коем случае не затронуть уже
/// проверенный и сданный консольный код.
/// </summary>
public class MessengerContext
{
    public UserRepository Users { get; } = new();
    public GroupRepository Groups { get; } = new();
    public ChannelRepository Channels { get; } = new();
    public MessageRepository Messages { get; } = new();

    private int clock = 0;

    public int Tick()
    {
        return ++clock;
    }

    public void SeedDemoData()
    {
        User anna = Users.add("anna", "anna123");
        User boris = Users.add("boris", "boris123");
        User vera = Users.add("vera", "vera123");
        User oleg = Users.add("oleg", "oleg123");
        _ = oleg; // пока без собственных данных — как и в консольной версии

        Messages.sendPersonalMessage(boris, anna, "Привет! Как продвигается курсовая?", Tick());

        Group group = Groups.create("Команда 7", anna, Tick());
        group.addMember(anna, boris, Tick());
        GroupMessage gm = group.sendMessage(anna, "Привет команде, статус по заданию в канале", Messages.nextId(), Tick());
        Messages.add(gm);

        Channel channel = Channels.create("Объявления деканата", vera);
        channel.subscribe(anna);
        channel.subscribe(boris);
        ChannelPost cp = channel.publish(vera, "Расписание зачётной сессии опубликовано.", Messages.nextId(), Tick());
        Messages.add(cp);
    }
}
