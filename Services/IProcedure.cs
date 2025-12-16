using SurgeonQualityDashboard.Core.Model;

namespace SurgeonQualityDashboard.Services
{

    public interface IProcedure
    {
        List<ProcedureDto> GetProcedures(string SurgeonNpi, DateTime startDate, DateTime endDate);

        Task<List<ProcedureDto>> GetProceduresAsync();
        Task<List<ProcedureDto>> GetProceduresBySurgeonAsync(string SurgeonNpi, DateTime startDate, DateTime endDate);
        Task UpdateProcedureAsync(ProcedureDto procedure);
    }

}
