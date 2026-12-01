using ScrapDealer.Shared.Abstractions.Commands;

namespace ScrapDealer.Application.Commands.Users;

public record RemoveUserCommand(Guid Id) : ICommand;
