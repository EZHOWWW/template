using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly List<User> _users;
    private long _lastId = 0;

    public UserRepository()
    {
        _users = new List<User>();
    }

    public Task<User?> FindUserByName(string name)
    {
        User? user = _users.FirstOrDefault(u => u.Name == name);
        return Task.FromResult(user);
    }

    public Task AddUser(string name, string password)
    {
        var newUser = new User(++_lastId, name, password);
        _users.Add(newUser);
        return Task.CompletedTask;
    }
}
