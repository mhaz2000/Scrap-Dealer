using ScrapDealer.Domain.Entities;
using ScrapDealer.Domain.Repositories.Base;

namespace ScrapDealer.Domain.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<bool> RemoveUserAsync(Guid id);
    }
}
