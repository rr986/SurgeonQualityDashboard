using SurgeonQualityDashboard.Core.Model;
using SurgeonQualityDashboard.Repositories;

namespace SurgeonQualityDashboard.Services
{
    public class ProcedureLogService : IProcedureLog
    {
        private readonly IProcedureLogRepository _procedureLogRepository;

        public ProcedureLogService(IProcedureLogRepository procedureLogRepository)
        {
            _procedureLogRepository = procedureLogRepository;
        }

        public async Task<ProcedureLog> UpsertProcedureLogAsync(int procedureId, string indications, string procedurePerformed)
        {
            var procedureLog = await _procedureLogRepository.GetByProcedureIdAsync(procedureId);
            if (procedureLog == null)
            {
                procedureLog = new ProcedureLog
                {
                    ProcedureId = procedureId,
                    Indications = indications ?? string.Empty,
                    ProcedurePerformed = procedurePerformed ?? string.Empty
                };
                await _procedureLogRepository.CreateAsync(procedureLog);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(indications))
                {
                    procedureLog.Indications = indications;
                }
                if (!string.IsNullOrWhiteSpace(procedurePerformed))
                {
                    procedureLog.ProcedurePerformed = procedurePerformed;
                }
                procedureLog.DateUpdated = DateTime.UtcNow;
                await _procedureLogRepository.UpdateAsync(procedureLog);
            }
            return procedureLog;
        }
    }
}