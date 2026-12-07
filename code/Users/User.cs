namespace Messenger.Users;

using Messenger.Messages;
using Messenger.Observers;
using Messenger.UI;

/// <summary>
/// Пользователь. Реализует Observer (паттерн «Наблюдатель» — см.
/// система.puml): Group/Channel/MessageRepository рассылают notify() всем
/// заинтересованным пользователям при новом сообщении, не зная заранее,
/// как каждый из них «получает» уведомление — здесь это просто печать
/// в консоль, в реальной системе было бы push-уведомление.
/// </summary>
public class User : Observer
{
    public int id;
    public string login;
    private string passwordHash;
    public UserStatus status;

    public User(int id, string login, string passwordHash)
    {
        ConsolePanes.log($"User.create(id={id}, login={login})");
        this.id = id;
        this.login = login;
        this.passwordHash = passwordHash;
        this.status = UserStatus.Active;
    }

    public bool checkPassword(string password)
    {
        ConsolePanes.log($"User.checkPassword(login={login})");
        return passwordHash == hash(password);
    }

    public bool isActive()
    {
        return status == UserStatus.Active;
    }

    public void ban()
    {
        ConsolePanes.log($"User.ban(login={login})");
        status = UserStatus.Banned;
    }

    public void notify(Message message)
    {
        Console.WriteLine($"  \U0001F514 {login} получил уведомление: {message.previewFor(this)}");
    }

    public static string hash(string password)
    {
        // Для учебного проекта — не настоящий криптографический хеш,
        // только чтобы не хранить пароль в открытом виде в памяти.
        unchecked
        {
            int h = 17;
            foreach (char c in password) h = h * 31 + c;
            return h.ToString("x8");
        }
    }
}
