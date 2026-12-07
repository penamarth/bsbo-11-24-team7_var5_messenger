namespace Messenger.Users;

using System.Collections.Generic;
using System.Linq;
using Messenger.UI;

/// <summary>
/// Единственный источник истины о зарегистрированных пользователях
/// (см. «модель предметной области.md»). Регистрация пользователей
/// администратором выполняется отдельно и здесь не реализуется — при
/// старте приложение просто заполняет репозиторий демо-пользователями
/// (см. MessengerApp.seedDemoData()).
/// </summary>
public class UserRepository
{
    private List<User> users = new();

    public User add(string login, string password)
    {
        ConsolePanes.log($"UserRepository.add(login={login})");
        if (exists(login))
        {
            throw new System.InvalidOperationException(
                $"Пользователь с логином «{login}» уже зарегистрирован (ПРАВ1).");
        }

        int id = users.Select(u => u.id).DefaultIfEmpty(0).Max() + 1;
        User user = new(id, login, User.hash(password));
        users.Add(user);
        return user;
    }

    public bool exists(string login)
    {
        ConsolePanes.log($"UserRepository.exists(login={login})");
        return users.Any(u => u.login == login);
    }

    public User? findByLogin(string login)
    {
        ConsolePanes.log($"UserRepository.findByLogin(login={login})");
        return users.FirstOrDefault(u => u.login == login);
    }

    public User? findById(int id)
    {
        return users.FirstOrDefault(u => u.id == id);
    }

    public List<User> all()
    {
        return users;
    }
}
