using Al_QattawiPoultryAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace Al_QattawiPoultryAPI.Data
{
    public class PushSubscriptionRepository
    {
        private readonly AppDbContext _db;
        public PushSubscriptionRepository(AppDbContext db) => _db = db;

        public Task AddAsync(PushSubscriptionModel sub)
        {
            _db.PushSubscriptions.Add(sub);
            return _db.SaveChangesAsync();
        }

        public Task<List<PushSubscriptionModel>> GetAllAsync() =>
            _db.PushSubscriptions.ToListAsync();

        public async Task DeleteAsync(PushSubscriptionModel sub)
        {
            _db.PushSubscriptions.Remove(sub);
            await _db.SaveChangesAsync();
        }
    }
}
