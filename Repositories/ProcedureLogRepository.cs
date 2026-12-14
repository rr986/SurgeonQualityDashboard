using SurgeonQualityDashboard.Data;
using SurgeonQualityDashboard.Core.Model;
using SurgeonQualityDashboard.Repositories;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SurgeonQualityDashboard.Repositories
{
    public class ProcedureLogRepository : IProcedureLogRepository
    {

        private readonly ApplicationDbContext _context;
        public ProcedureLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ProcedureLog?> GetByProcedureIdAsync(int procedureId)
        {
            return await _context.ProcedureLogs
                .Where(pl => pl.ProcedureId == procedureId && !pl.Deleted)
                .OrderByDescending(pl => pl.DateUpdated ?? pl.DateEntered).ThenByDescending(pl => pl.Id)
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(ProcedureLog procedureLog)
        {
            await _context.ProcedureLogs.AddAsync(procedureLog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProcedureLog procedureLog)
        {
            _context.ProcedureLogs.Update(procedureLog);
            await _context.SaveChangesAsync();
        }
    }
}