using Microsoft.EntityFrameworkCore;
using SurgeonQualityDashboard.Data;
using SurgeonQualityDashboard.Core.Model;


namespace SurgeonQualityDashboard.Services
{

    public class ProcedureService : IProcedure
    {
        private readonly ApplicationDbContext _context;
        public ProcedureService(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<ProcedureDto> GetProcedures(string SurgeonNpi, DateTime startDate, DateTime endDate)
        {
            var procedures = new List<ProcedureDto>();

            return procedures;
        }
        public async Task<List<ProcedureDto>> GetProceduresAsync()
        {
            return await _context.Procedures
                .Include(p => p.Surgeon)
                .Include(p => p.Complication)
                .OrderBy(p => p.Surgeon.LastName)
                .Select(p => new ProcedureDto
                {
                    ProcedureId = p.Id,
                    Surgeon = p.Surgeon != null ? $"{p.Surgeon.FirstName} {p.Surgeon.LastName}" : string.Empty,
                    Specialty = p.Specialty,
                    Indications = p.Indications,
                    ProcedurePerformed = p.ProcedurePerformed,
                    Complication_Description = p.Complication != null ? p.Complication.Description : string.Empty,
                    ProcedureDate = p.ProcedureDate
                })
                .ToListAsync();
        }
        public async Task<List<ProcedureDto>> GetProceduresBySurgeonAsync(string SurgeonNpi, DateTime startDate, DateTime endDate)
        {
            return await _context.Procedures
                .Include(p => p.Surgeon)
                .Include(p => p.Complication)
                .Include(p => p.ProcedureLogs)
                .Where(p => p.SurgeonNpi == SurgeonNpi
                     && p.ProcedureDate >= startDate
                     && p.ProcedureDate <= endDate)
                .Select(p => new ProcedureDto
                {
                    ProcedureId = p.Id,
                    Surgeon = p.Surgeon != null ? $"{p.Surgeon.FirstName} {p.Surgeon.LastName}" : string.Empty,
                    Specialty = p.Specialty,
                    Indications = p.ProcedureLogs != null && p.ProcedureLogs.Any(log => !string.IsNullOrEmpty(log.Indications))
                        ? p.ProcedureLogs.FirstOrDefault(log => !string.IsNullOrEmpty(log.Indications)).Indications
                        : p.Indications,
                    ProcedurePerformed = p.ProcedureLogs != null && p.ProcedureLogs.Any(log => !string.IsNullOrEmpty(log.ProcedurePerformed))
                        ? p.ProcedureLogs.FirstOrDefault(log => !string.IsNullOrEmpty(log.ProcedurePerformed)).ProcedurePerformed
                        : p.ProcedurePerformed,
                    Complication_Description = p.Complication != null ? p.Complication.Description : string.Empty,
                    ProcedureDate = p.ProcedureDate,
                    OriginalValues = new ProcedureRawData
                        {
                            Indications = p.Indications,
                            ProcedurePerformed = p.ProcedurePerformed
                        }

                })
                .ToListAsync();
        }
        public async Task UpdateProcedureAsync(ProcedureDto dto)
        {
            var procedure = await _context.Procedures
                .Include(p => p.Complication)
                .FirstOrDefaultAsync(p => p.Id == dto.ProcedureId);

            if (procedure != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.Complication_Description))
                {
                    if (procedure.Complication == null)
                    {
                        procedure.Complication = new Complication
                        {
                            Procedure = procedure // ✅ Set the required navigation property
                        };
                    }

                    procedure.Complication.Description = dto.Complication_Description;
                }
                else
                {
                    if (procedure.Complication != null)
                        _context.Complications.Remove(procedure.Complication);
                }
                await _context.SaveChangesAsync();
            }
        }

    }

}
