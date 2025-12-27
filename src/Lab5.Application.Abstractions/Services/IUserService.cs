using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;

public interface IUserService
{
    Task<LoginResult> Login(long accountId, int pin);
}
