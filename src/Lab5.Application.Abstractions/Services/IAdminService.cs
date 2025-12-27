using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

public interface IAdminService
{
    Task<AdminLoginResult> Login(string password);

    Task CreateAccount(long userId, int pin);
}
