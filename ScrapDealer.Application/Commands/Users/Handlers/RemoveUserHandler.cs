using ScrapDealer.Domain.Repositories;
using ScrapDealer.Shared.Abstractions.Commands;
using ScrapDealer.Shared.Abstractions.Exceptions;

namespace ScrapDealer.Application.Commands.Users.Handlers;

internal sealed class RemoveUserHandler(IUserRepository userRepository) : ICommandHandler<RemoveUserCommand>
{
    public async Task Handle(RemoveUserCommand request, CancellationToken cancellationToken)
    {
        var removed = await userRepository.RemoveUserAsync(request.Id);
        if (!removed)
            throw new BusinessException("کاربر یافت نشد.");
    }
}
