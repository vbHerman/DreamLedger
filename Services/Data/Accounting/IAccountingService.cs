using DreamLedger.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Services
{
    public interface IAccountingService
    {
        Task<bool> AddRecordAsync(Record record);
        Task<IEnumerable<Record>> GetRecordsAsync(DateTime start, DateTime end);
    }
}
