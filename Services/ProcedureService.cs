using Microsoft.EntityFrameworkCore;
using SurgeonQualityDashboard.Data;
using SurgeonQualityDashboard.Core.Model;

namespace SurgeonQualityDashboard.Services;

public class ProcedureService : IProcedure
{
    private readonly ApplicationDbContext _context;
    public ProcedureService(ApplicationDbContext context) => _context = context;

    public List<ProcedureDto> GetProcedures(string SurgeonNpi, DateTime startDate, DateTime endDate)
        => Project(Filter(SurgeonNpi, startDate, endDate)).ToList();

    public Task<List<ProcedureDto>> GetProceduresAsync()
        => Project(_context.Procedures.Where(p => !p.Deleted)).ToListAsync();

    public Task<List<ProcedureDto>> GetProceduresBySurgeonAsync(string SurgeonNpi, DateTime startDate, DateTime endDate)
        => Project(Filter(SurgeonNpi, startDate, endDate)).ToListAsync();

    private IQueryable<Procedure> Filter(string surgeonNpi, DateTime startDate, DateTime endDate)
    {
        if (string.IsNullOrWhiteSpace(surgeonNpi)) throw new ArgumentException("A surgeon NPI is required.", nameof(surgeonNpi));
        if (startDate.Date > endDate.Date) throw new ArgumentException("Start date must not follow end date.");
        var npi = surgeonNpi.Trim();
        var start = startDate.Date;
        if (endDate.Date == DateTime.MaxValue.Date) throw new ArgumentOutOfRangeException(nameof(endDate));
        var endExclusive = endDate.Date.AddDays(1);
        return _context.Procedures.Where(p => !p.Deleted && p.SurgeonNpi == npi && p.ProcedureDate >= start && p.ProcedureDate < endExclusive);
    }

    private static IQueryable<ProcedureDto> Project(IQueryable<Procedure> query)
        => query.AsNoTracking().OrderByDescending(p => p.ProcedureDate).ThenBy(p => p.Id).Select(p => new ProcedureDto
        {
            ProcedureId = p.Id,
            Surgeon = p.Surgeon != null ? p.Surgeon.FirstName + " " + p.Surgeon.LastName : string.Empty,
            Specialty = p.Specialty,
            Indications = p.ProcedureLogs.Where(log => !log.Deleted)
                .OrderByDescending(log => log.DateUpdated ?? log.DateEntered).ThenByDescending(log => log.Id)
                .Select(log => (string?)log.Indications).FirstOrDefault() ?? p.Indications,
            ProcedurePerformed = p.ProcedureLogs.Where(log => !log.Deleted)
                .OrderByDescending(log => log.DateUpdated ?? log.DateEntered).ThenByDescending(log => log.Id)
                .Select(log => (string?)log.ProcedurePerformed).FirstOrDefault() ?? p.ProcedurePerformed,
            HasComplication = p.Complication != null && !p.Complication.Deleted && p.Complication.Description != "",
            Complication_Description = p.Complication != null && !p.Complication.Deleted ? p.Complication.Description : string.Empty,
            ProcedureDate = p.ProcedureDate,
            OriginalValues = new ProcedureRawData { Indications = p.Indications, ProcedurePerformed = p.ProcedurePerformed }
        });

    public async Task UpdateProcedureAsync(ProcedureDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.ProcedureId <= 0) throw new ArgumentOutOfRangeException(nameof(dto.ProcedureId));
        if ((dto.Indications?.Length ?? 0) > 1024 || (dto.ProcedurePerformed?.Length ?? 0) > 1024 ||
            (dto.Complication_Description?.Length ?? 0) > 4000) throw new ArgumentException("Procedure text exceeds its allowed length.");
        var procedure = await _context.Procedures.Include(p => p.Complication)
            .FirstOrDefaultAsync(p => p.Id == dto.ProcedureId && !p.Deleted)
            ?? throw new KeyNotFoundException("Procedure not found.");
        var log = await _context.ProcedureLogs.Where(log => log.ProcedureId == procedure.Id && !log.Deleted)
            .OrderByDescending(log => log.DateUpdated ?? log.DateEntered).ThenByDescending(log => log.Id).FirstOrDefaultAsync();
        if (log == null)
        {
            log = new ProcedureLog { ProcedureId = procedure.Id, SurgeonNpi = procedure.SurgeonNpi, DateEntered = DateTime.UtcNow };
            _context.ProcedureLogs.Add(log);
        }
        log.Indications = dto.Indications?.Trim() ?? string.Empty;
        log.ProcedurePerformed = dto.ProcedurePerformed?.Trim() ?? string.Empty;
        log.DateUpdated = DateTime.UtcNow;
        var description = dto.Complication_Description?.Trim() ?? string.Empty;
        if (description.Length > 0)
        {
            if (procedure.Complication == null)
            {
                procedure.Complication = new Complication { Procedure = procedure, ProcedureId = procedure.Id, DateEntered = DateTime.UtcNow };
            }
            procedure.Complication.Description = description;
            procedure.Complication.Deleted = false;
            procedure.Complication.DateUpdated = DateTime.UtcNow;
        }
        else if (procedure.Complication != null)
        {
            _context.Complications.Remove(procedure.Complication);
        }
        procedure.DateUpdated = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
