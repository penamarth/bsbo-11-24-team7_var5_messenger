namespace Messenger.Application;

using System;
using System.Collections.Generic;
using System.Linq;
using Messenger.Channels;
using Messenger.Groups;
using Messenger.Messages;
using Messenger.UI;
using Messenger.Users;

/// <summary>
/// Консольное приложение «Мессенджер NextGen» (вариант 5) — реализация
/// трёх прецедентов (Личный чат, Групповой чат, Каналы) поверх архитектуры
/// из система.puml. Вход/отключение — предусловие (см. Видение.md), а не
/// отдельный прецедент, поэтому здесь это просто экран логина перед
/// главным меню.
/// </summary>
public class MessengerApp
{
    private UserRepository userRepo = new();
    private GroupRepository groupRepo = new();
    private ChannelRepository channelRepo = new();
    private MessageRepository messageRepo = new();

    private User? currentUser;
    private int clock = 0;

    private int tick()
    {
        return ++clock;
    }

    public void run()
    {
        ConsolePanes.log("MessengerApp.run()");
        seedDemoData();

        Console.WriteLine("===== Мессенджер NextGen =====");
        Console.WriteLine("Демо-пользователи (логин / пароль): anna/anna123, boris/boris123, vera/vera123, oleg/oleg123");

        for (; ; )
        {
            if (currentUser == null)
            {
                if (!loginScreen())
                {
                    Console.WriteLine("До встречи!");
                    return;
                }
                continue;
            }

            mainMenu();
        }
    }

    private void seedDemoData()
    {
        ConsolePanes.log("MessengerApp.seedDemoData()");
        User anna = userRepo.add("anna", "anna123");
        User boris = userRepo.add("boris", "boris123");
        User vera = userRepo.add("vera", "vera123");
        User oleg = userRepo.add("oleg", "oleg123");

        // Немного истории, чтобы сразу было что посмотреть.
        messageRepo.sendPersonalMessage(boris, anna, "Привет! Как продвигается курсовая?", tick());

        Group group = groupRepo.create("Команда 7", anna, tick());
        group.addMember(anna, boris, tick());
        GroupMessage gm = group.sendMessage(anna, "Привет команде, статус по заданию в канале", messageRepo.nextId(), tick());
        messageRepo.add(gm);

        Channel channel = channelRepo.create("Объявления деканата", vera);
        channel.subscribe(anna);
        channel.subscribe(boris);
        ChannelPost cp = channel.publish(vera, "Расписание зачётной сессии опубликовано.", messageRepo.nextId(), tick());
        messageRepo.add(cp);
    }

    // ===================== Вход / выход =====================

    private bool loginScreen()
    {
        ConsolePanes.log("MessengerApp.loginScreen()");
        Console.WriteLine();
        Console.WriteLine("----- Вход -----");
        Console.Write("Логин (или Enter, чтобы выйти из программы): ");
        string? login = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(login))
        {
            return false;
        }

        Console.Write("Пароль: ");
        string? password = Console.ReadLine() ?? "";

        User? user = userRepo.findByLogin(login.Trim());
        if (user == null || !user.checkPassword(password))
        {
            Console.WriteLine("Неверный логин или пароль.");
            return true;
        }

        if (!user.isActive())
        {
            Console.WriteLine("Этот пользователь аннулирован (заблокирован) и не может войти (ПРАВ2).");
            return true;
        }

        currentUser = user;
        Console.WriteLine($"Добро пожаловать, {user.login}!");

        List<PersonalMessage> delivered = messageRepo.deliverPendingFor(user);
        if (delivered.Count > 0)
        {
            Console.WriteLine($"Пока вас не было, пришло личных сообщений: {delivered.Count}.");
        }

        return true;
    }

    private void logout()
    {
        ConsolePanes.log($"MessengerApp.logout(user={currentUser?.login})");
        Console.WriteLine($"{currentUser?.login}, до скорого!");
        currentUser = null;
    }

    // ===================== Главное меню =====================

    private void mainMenu()
    {
        ConsolePanes.log("MessengerApp.mainMenu()");
        Console.WriteLine();
        Console.WriteLine($"===== Главное меню ({currentUser!.login}) =====");
        Console.WriteLine("1. Личные чаты");
        Console.WriteLine("2. Группы");
        Console.WriteLine("3. Каналы");
        Console.WriteLine("4. Выйти из аккаунта");
        Console.Write("> ");

        switch (Console.ReadLine())
        {
            case "1":
                personalChatsMenu();
                break;
            case "2":
                groupsMenu();
                break;
            case "3":
                channelsMenu();
                break;
            case "4":
                logout();
                break;
            default:
                Console.WriteLine("Неизвестный пункт меню.");
                break;
        }
    }

    // ===================== Личный чат =====================

    private void personalChatsMenu()
    {
        ConsolePanes.log("MessengerApp.personalChatsMenu()");
        List<User> others = userRepo.all().Where(u => u.id != currentUser!.id).ToList();
        if (others.Count == 0)
        {
            Console.WriteLine("Других пользователей пока нет.");
            return;
        }

        Console.WriteLine("----- Личные чаты -----");
        for (int i = 0; i < others.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {others[i].login}");
        }
        Console.Write("Выберите собеседника (или Enter, чтобы вернуться): ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return;
        if (!int.TryParse(input, out int choice) || choice < 1 || choice > others.Count)
        {
            Console.WriteLine("Неверный выбор.");
            return;
        }

        personalChatWith(others[choice - 1]);
    }

    private void personalChatWith(User other)
    {
        ConsolePanes.log($"MessengerApp.personalChatWith(other={other.login})");

        for (; ; )
        {
            // Открыли чат — доставленные сообщения от собеседника считаем прочитанными.
            List<PersonalMessage> history = messageRepo.personalHistory(currentUser!, other);
            foreach (PersonalMessage m in history.Where(m => m.receiver.id == currentUser!.id))
            {
                messageRepo.markRead(m.id, currentUser!);
            }

            Console.WriteLine();
            Console.WriteLine($"----- Чат с {other.login} -----");
            if (history.Count == 0)
            {
                Console.WriteLine("(сообщений пока нет)");
            }
            foreach (PersonalMessage m in history)
            {
                string from = m.sender.id == currentUser!.id ? "Вы" : other.login;
                Console.WriteLine($"  [{m.id}] {from}: {messageLine(m)}");
            }

            Console.WriteLine("1. Отправить сообщение");
            Console.WriteLine("2. Отменить своё неотправленное сообщение");
            Console.WriteLine("0. Назад");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Текст сообщения: ");
                    string? text = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        messageRepo.sendPersonalMessage(currentUser!, other, text.Trim(), tick());
                        Console.WriteLine("Отправлено.");
                    }
                    break;
                case "2":
                    Console.Write("ID сообщения для отмены: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        try
                        {
                            messageRepo.cancelMessage(id, currentUser!);
                            Console.WriteLine("Сообщение отменено.");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"Нельзя отменить: {ex.Message}");
                        }
                    }
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }
    }

    private static string messageLine(PersonalMessage m)
    {
        if (m.status == MessageStatus.Cancelled)
        {
            return "(сообщение отменено)";
        }
        string status = m.status switch
        {
            MessageStatus.Sent => "отправлено",
            MessageStatus.Delivered => "доставлено",
            MessageStatus.Read => "прочитано",
            _ => "?",
        };
        return $"«{m.text}» ({status})";
    }

    // ===================== Группы =====================

    private void groupsMenu()
    {
        ConsolePanes.log("MessengerApp.groupsMenu()");
        List<Group> myGroups = groupRepo.forMember(currentUser!);

        Console.WriteLine();
        Console.WriteLine("----- Группы -----");
        if (myGroups.Count == 0)
        {
            Console.WriteLine("Вы пока не состоите ни в одной группе.");
        }
        for (int i = 0; i < myGroups.Count; i++)
        {
            string role = myGroups[i].admin.id == currentUser!.id ? ", вы администратор" : "";
            Console.WriteLine($"{i + 1}. {myGroups[i].name} ({myGroups[i].getMembers().Count} участников{role})");
        }
        Console.WriteLine("с. Создать группу");
        Console.Write("Выберите группу, «с» для создания, или Enter для возврата: ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input)) return;

        if (input.Trim().ToLowerInvariant() is "с" or "c" or "create")
        {
            createGroup();
            return;
        }

        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= myGroups.Count)
        {
            openGroup(myGroups[choice - 1]);
        }
        else
        {
            Console.WriteLine("Неверный выбор.");
        }
    }

    private void createGroup()
    {
        ConsolePanes.log("MessengerApp.createGroup()");
        Console.Write("Название группы: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) return;

        Group group = groupRepo.create(name.Trim(), currentUser!, tick());
        Console.WriteLine($"Группа «{group.name}» создана, вы её администратор.");
    }

    private void openGroup(Group group)
    {
        ConsolePanes.log($"MessengerApp.openGroup(group={group.name})");
        bool isAdmin = group.admin.id == currentUser!.id;

        for (; ; )
        {
            Console.WriteLine();
            Console.WriteLine($"----- Группа «{group.name}» -----");
            foreach (GroupMessage m in group.historyFor(currentUser!))
            {
                Console.WriteLine($"  {m.sender.login}: «{m.text}»");
            }

            Console.WriteLine("1. Написать сообщение");
            if (isAdmin)
            {
                Console.WriteLine("2. Добавить участника");
                Console.WriteLine("3. Удалить участника");
            }
            else
            {
                Console.WriteLine("4. Выйти из группы");
            }
            Console.WriteLine("0. Назад");
            Console.Write("> ");

            string? choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Текст сообщения: ");
                        string? text = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            GroupMessage gm = group.sendMessage(currentUser!, text.Trim(), messageRepo.nextId(), tick());
                            messageRepo.add(gm);
                        }
                        break;
                    case "2" when isAdmin:
                        addGroupMember(group);
                        break;
                    case "3" when isAdmin:
                        removeGroupMember(group);
                        break;
                    case "4" when !isAdmin:
                        group.removeMember(currentUser!, currentUser!);
                        Console.WriteLine("Вы вышли из группы.");
                        return;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Нельзя: {ex.Message}");
            }
        }
    }

    private void addGroupMember(Group group)
    {
        List<User> candidates = userRepo.all().Where(u => !group.isMember(u)).ToList();
        if (candidates.Count == 0)
        {
            Console.WriteLine("Добавлять некого — все пользователи уже в группе.");
            return;
        }
        for (int i = 0; i < candidates.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {candidates[i].login}");
        }
        Console.Write("Кого добавить: ");
        if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= candidates.Count)
        {
            group.addMember(currentUser!, candidates[choice - 1], tick());
            Console.WriteLine("Участник добавлен.");
        }
    }

    private void removeGroupMember(Group group)
    {
        List<User> removable = group.getMembers().Where(u => u.id != group.admin.id).ToList();
        if (removable.Count == 0)
        {
            Console.WriteLine("Удалять некого.");
            return;
        }
        for (int i = 0; i < removable.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {removable[i].login}");
        }
        Console.Write("Кого удалить: ");
        if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= removable.Count)
        {
            group.removeMember(currentUser!, removable[choice - 1]);
            Console.WriteLine("Участник удалён.");
        }
    }

    // ===================== Каналы =====================

    private void channelsMenu()
    {
        ConsolePanes.log("MessengerApp.channelsMenu()");
        List<Channel> all = channelRepo.all();

        Console.WriteLine();
        Console.WriteLine("----- Каналы -----");
        for (int i = 0; i < all.Count; i++)
        {
            string subscribed = all[i].isSubscriber(currentUser!) ? ", вы подписаны" : "";
            string admin = all[i].isAdmin(currentUser!) ? ", вы администратор" : "";
            Console.WriteLine($"{i + 1}. {all[i].name} ({all[i].subscriberCount()} подписчиков{subscribed}{admin})");
        }
        Console.WriteLine("с. Создать канал");
        Console.Write("Выберите канал, «с» для создания, или Enter для возврата: ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input)) return;

        if (input.Trim().ToLowerInvariant() is "с" or "c" or "create")
        {
            createChannel();
            return;
        }

        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= all.Count)
        {
            openChannel(all[choice - 1]);
        }
        else
        {
            Console.WriteLine("Неверный выбор.");
        }
    }

    private void createChannel()
    {
        ConsolePanes.log("MessengerApp.createChannel()");
        Console.Write("Название канала: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) return;

        Channel channel = channelRepo.create(name.Trim(), currentUser!);
        Console.WriteLine($"Канал «{channel.name}» создан, вы его администратор.");
    }

    private void openChannel(Channel channel)
    {
        ConsolePanes.log($"MessengerApp.openChannel(channel={channel.name})");
        bool isAdmin = channel.isAdmin(currentUser!);
        bool isSubscriber = channel.isSubscriber(currentUser!);

        for (; ; )
        {
            Console.WriteLine();
            Console.WriteLine($"----- Канал «{channel.name}» -----");
            foreach (ChannelPost post in channel.getFeed())
            {
                Console.WriteLine($"  {post.sender.login}: «{post.text}»");
            }

            if (isAdmin)
            {
                Console.WriteLine("1. Опубликовать");
            }
            else if (isSubscriber)
            {
                Console.WriteLine("2. Отписаться");
            }
            else
            {
                Console.WriteLine("3. Подписаться");
            }
            Console.WriteLine("0. Назад");
            Console.Write("> ");

            string? choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1" when isAdmin:
                        Console.Write("Текст публикации: ");
                        string? text = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            ChannelPost cp = channel.publish(currentUser!, text.Trim(), messageRepo.nextId(), tick());
                            messageRepo.add(cp);
                        }
                        break;
                    case "2" when isSubscriber:
                        channel.unsubscribe(currentUser!);
                        Console.WriteLine("Вы отписались.");
                        isSubscriber = false;
                        break;
                    case "3" when !isSubscriber && !isAdmin:
                        channel.subscribe(currentUser!);
                        Console.WriteLine("Вы подписались.");
                        isSubscriber = true;
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Нельзя: {ex.Message}");
            }
        }
    }
}
