using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Repositories;

public interface IUserRepository
{
    Task<User?> FindUserByName(string name);

    Task AddUser(string name, string password);
}
