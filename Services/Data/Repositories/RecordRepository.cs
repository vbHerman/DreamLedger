using DreamLedger.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DreamLedger.Services.Data.Repositories
{

    public class RecordRepository : IRecordRepository
    {
        private readonly AppDbContext _context;
        public RecordRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(DreamLedger.Models.Record record)
        {
            await _context.Records.AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DreamLedger.Models.Record record)
        {
            _context.Records.Update(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(DreamLedger.Models.Record record)
        {
            _context.Records.Remove(record);
            await _context.SaveChangesAsync();
        }

        public async Task<DreamLedger.Models.Record> GetByIdAsync(int id)
            => await _context.Records.FindAsync(id);

        public async Task<IEnumerable<DreamLedger.Models.Record>> GetAllAsync(Expression<Func<DreamLedger.Models.Record, bool>> filter = null)
        {
            var query = _context.Records.AsQueryable();
            if (filter != null)
                query = query.Where(filter);
            return await query.ToListAsync();
        }
    }
}
