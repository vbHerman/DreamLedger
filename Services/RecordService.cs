using DreamLedger.Models;
using DreamLedger.Services.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Services
{
    public class RecordService
    {
        private readonly IRecordRepository _recordRepo;
        public RecordService(IRecordRepository recordRepo) => _recordRepo = recordRepo;

        public async Task AddIncomeAsync(int charId, string itemName, long price, int quantity, DateTime occurredAt, string note = "")
        {
            var record = new Record
            {
                CharacterId = charId,
                ItemName = itemName,
                Price = price,
                Quantity = quantity,
                Type = 1,  // 收入
                OccurredAt = occurredAt,
                Note = note
            };
            await _recordRepo.AddAsync(record);
        }

        public async Task<IEnumerable<Record>> GetRecordsByDateRangeAsync(int charId, DateTime from, DateTime to)
        {
            return await _recordRepo.GetAllAsync(r => r.CharacterId == charId && r.OccurredAt >= from && r.OccurredAt <= to);
        }
    }
}
