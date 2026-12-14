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
            if (procedureId <= 0) throw new ArgumentOutOfRangeException(nameof(procedureId));
            if ((indications?.Length ?? 0) > 1024 || (procedurePerformed?.Length ?? 0) > 1024)
                throw new ArgumentException("Procedure text exceeds its allowed length.");
            var procedureLog = await _procedureLogRepository.GetByProcedureIdAsync(procedureId);
            if (procedureLog == null)
            {
                procedureLog = new ProcedureLog
                {
                    ProcedureId = procedureId,
                    DateEntered = DateTime.UtcNow,
                    Indications = indications ?? string.Empty,
                    ProcedurePerformed = procedurePerformed ?? string.Empty
                };
                await _procedureLogRepository.CreateAsync(procedureLog);
            }
            else
            {
                procedureLog.Indications = indications?.Trim() ?? string.Empty;
                procedureLog.ProcedurePerformed = procedurePerformed?.Trim() ?? string.Empty;
                procedureLog.DateUpdated = DateTime.UtcNow;
                await _procedureLogRepository.UpdateAsync(procedureLog);
            }
            return procedureLog;
        }
    }
}