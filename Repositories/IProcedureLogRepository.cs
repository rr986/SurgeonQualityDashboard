using SurgeonQualityDashboard.Core.Model;
using System.Threading.Tasks;

namespace SurgeonQualityDashboard.Repositories
{
    public interface IProcedureLogRepository
    {
        Task<ProcedureLog?> GetByProcedureIdAsync(int procedureId);
        Task CreateAsync(ProcedureLog procedureLog);
        Task UpdateAsync(ProcedureLog procedureLog);
    }
}