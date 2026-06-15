using DreamLedger.Models;
using System.Linq.Expressions;

namespace DreamLedger.Services.Data.Repositories
{
    public interface IRecordRepository
    {
        Task AddAsync(DreamLedger.Models.Record record);
        Task UpdateAsync(DreamLedger.Models.Record record);
        Task DeleteAsync(DreamLedger.Models.Record record);
        Task<DreamLedger.Models.Record> GetByIdAsync(int id);
        Task<IEnumerable<DreamLedger.Models.Record>> GetAllAsync(Expression<Func<DreamLedger.Models.Record, bool>> filter = null);
    }
}
