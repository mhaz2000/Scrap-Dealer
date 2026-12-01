using Microsoft.EntityFrameworkCore;
using ScrapDealer.Domain.Entities;
using ScrapDealer.Domain.Repositories;
using ScrapDealer.Infrastructure.EF.Contexts;
using ScrapDealer.Infrastructure.EF.Repositories.Base;

namespace ScrapDealer.Infrastructure.EF.Repositories
{
    internal sealed class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(WriteDbContext context) : base(context)
        {
        }

        public async Task<bool> RemoveUserAsync(Guid id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user is null)
                return false;

            var buyerIds = await _context.Buyers.IgnoreQueryFilters().Where(x => x.UserId == id).Select(x => x.Id).ToListAsync();
            var sellerIds = await _context.Sellers.IgnoreQueryFilters().Where(x => x.UserId == id).Select(x => x.Id).ToListAsync();
            var hasSaleOrder = await _context.SaleOrders.IgnoreQueryFilters().AnyAsync(x => sellerIds.Contains(x.SellerId));
            var hasContract = await _context.Contracts.IgnoreQueryFilters().AnyAsync(x => buyerIds.Contains(x.BuyerId)
                || _context.SaleOrders.IgnoreQueryFilters().Any(order => order.Id == x.SaleOrderId && sellerIds.Contains(order.SellerId)));
            if (hasSaleOrder || hasContract)
                throw new ScrapDealer.Shared.Abstractions.Exceptions.BusinessException("کاربری که سابقه سفارش فروش یا قرارداد دارد قابل حذف نیست.");

            var walletIds = await _context.Wallets.IgnoreQueryFilters()
                .Where(x => (x.BuyerId.HasValue && buyerIds.Contains(x.BuyerId.Value)) || (x.SellerId.HasValue && sellerIds.Contains(x.SellerId.Value)))
                .Select(x => x.Id).ToListAsync();
            _context.WalletTransactions.RemoveRange(await _context.WalletTransactions.IgnoreQueryFilters().Where(x => walletIds.Contains(x.WalletId)).ToListAsync());
            _context.Wallets.RemoveRange(await _context.Wallets.IgnoreQueryFilters().Where(x => walletIds.Contains(x.Id)).ToListAsync());
            _context.ScoreHistories.RemoveRange(await _context.ScoreHistories.IgnoreQueryFilters().Where(x => buyerIds.Contains(x.BuyerId) || sellerIds.Contains(x.SellerId)).ToListAsync());
            _context.UserDeviceTokens.RemoveRange(await _context.UserDeviceTokens.IgnoreQueryFilters().Where(x => x.UserId == id).ToListAsync());
            _context.UserRoles.RemoveRange(await _context.UserRoles.IgnoreQueryFilters().Where(x => x.UserId == id).ToListAsync());
            _context.Referrals.RemoveRange(await _context.Referrals.IgnoreQueryFilters().Where(x => x.ReferrerUserId == id || x.RefereeUserId == id).ToListAsync());
            _context.Rewards.RemoveRange(await _context.Rewards.IgnoreQueryFilters().Where(x => x.UserId == id).ToListAsync());
            _context.TicketMessages.RemoveRange(await _context.TicketMessages.IgnoreQueryFilters().Where(x => x.SenderId == id).ToListAsync());

            var notifications = await _context.Notifications
                .IgnoreQueryFilters()
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.UserIds?.RemoveAll(x => x == id);
                notification.SeenBy.RemoveAll(x => x == id);
            }


            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
    }
}
