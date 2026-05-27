using CashFlow.Domain.Entities;
using CashFlow.Domain.Interfaces;
using CashFlow.Infra.Data.Settings;
using MongoDB.Driver;

namespace CashFlow.Infra.Data.Repository
{
    public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(MongoDbSettings settings) : base(settings)
        {
        }

        public async Task<IEnumerable<Transaction>> GetAllToday()
        {
            var startOfDay = DateTime.Today;
            var endOfDay = startOfDay.AddDays(1);
            var filter = Builders<Transaction>.Filter.Gte(doc => doc.CreatedAt, startOfDay) &
                         Builders<Transaction>.Filter.Lt(doc => doc.CreatedAt, endOfDay);

            return await base.FilterBy(filter);
        }
    }
}
