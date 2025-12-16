using SurgeonQualityDashboard.Core.Model;

namespace SurgeonQualityDashboard.Services
{
    public interface IProcedureLog
    {
        Task<ProcedureLog> UpsertProcedureLogAsync(int procedureId, string indications, string procedurePerformed);
    }
}