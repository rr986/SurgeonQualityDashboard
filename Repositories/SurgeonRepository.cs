using SurgeonQualityDashboard.Data;
using SurgeonQualityDashboard.Core.Model;
using Microsoft.EntityFrameworkCore;

namespace SurgeonQualityDashboard.Repositories
{
    public class SurgeonRepository : ISurgeonRepository
    {
        private readonly ApplicationDbContext _context;

        public SurgeonRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Surgeon?> GetByNetworkIdAsync(string networkId)
        {
            return await _context.Surgeons.FirstOrDefaultAsync(s => s.NetworkId == networkId);
        }
    }
}