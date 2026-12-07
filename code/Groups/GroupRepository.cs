namespace Messenger.Groups;

using System.Collections.Generic;
using System.Linq;
using Messenger.UI;
using Messenger.Users;

public class GroupRepository
{
    private List<Group> groups = new();

    public Group create(string name, User admin, int now)
    {
        ConsolePanes.log($"GroupRepository.create(name={name}, admin={admin.login})");
        int id = groups.Select(g => g.id).DefaultIfEmpty(0).Max() + 1;
        Group group = new(id, name, admin, now);
        groups.Add(group);
        return group;
    }

    public Group? findById(int id)
    {
        return groups.FirstOrDefault(g => g.id == id);
    }

    public List<Group> all()
    {
        return groups;
    }

    public List<Group> forMember(User user)
    {
        return groups.Where(g => g.isMember(user)).ToList();
    }
}
