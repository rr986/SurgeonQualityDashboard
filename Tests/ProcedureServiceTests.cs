using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SurgeonQualityDashboard.Core.Model;
using SurgeonQualityDashboard.Data;
using SurgeonQualityDashboard.Services;
using Xunit;

public sealed class ProcedureServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly ProcedureService _service;
    private static readonly DateTime Day = new(2026, 11, 1);
    public ProcedureServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options);
        _context.Database.EnsureCreated();
        var surgeon = new Surgeon { Id = 1, Npi = "1111111111", NetworkId = "test1", FirstName = "Alex", LastName = "Example", DateEntered = Day };
        var other = new Surgeon { Id = 2, Npi = "2222222222", NetworkId = "test2", DateEntered = Day };
        _context.Surgeons.AddRange(surgeon, other);
        _context.Procedures.AddRange(
            new Procedure { Id = 1, SurgeonNpi = surgeon.Npi, ProcedureDate = Day.AddHours(18), DateEntered = Day, Indications = "Original", ProcedurePerformed = "Original procedure" },
            new Procedure { Id = 2, SurgeonNpi = other.Npi, ProcedureDate = Day, DateEntered = Day },
            new Procedure { Id = 3, SurgeonNpi = surgeon.Npi, ProcedureDate = Day, Deleted = true, DateEntered = Day },
            new Procedure { Id = 4, SurgeonNpi = surgeon.Npi, ProcedureDate = Day.AddDays(1), DateEntered = Day }
        );
        _context.ProcedureLogs.AddRange(
            new ProcedureLog { Id = 1, ProcedureId = 1, Indications = "Old edit", ProcedurePerformed = "Old procedure", DateEntered = Day },
            new ProcedureLog { Id = 2, ProcedureId = 1, Indications = "Latest edit", ProcedurePerformed = "Latest procedure", DateEntered = Day.AddHours(1) },
            new ProcedureLog { Id = 3, ProcedureId = 1, Indications = "Deleted edit", DateEntered = Day.AddHours(2), Deleted = true }
        );
        _context.SaveChanges();
        _context.ChangeTracker.Clear();
        _service = new ProcedureService(_context);
    }
    [Fact]
    public async Task DateFilterIncludesTheWholeEndDayAndExcludesOtherSurgeonsAndDeletedRows()
    {
        var rows = await _service.GetProceduresBySurgeonAsync(" 1111111111 ", Day, Day);
        Assert.Single(rows);
        Assert.Equal(1, rows[0].ProcedureId);
        Assert.Equal("Alex Example", rows[0].Surgeon);
        Assert.Equal("Latest edit", rows[0].Indications);
        Assert.Equal("Original", rows[0].OriginalValues.Indications);
        Assert.Empty(_context.ChangeTracker.Entries());
    }
    [Fact]
    public async Task SyncQueryMatchesAsyncQueryInsteadOfReturningAnEmptyPlaceholder()
    {
        var sync = _service.GetProcedures("1111111111", Day, Day);
        var asyncRows = await _service.GetProceduresBySurgeonAsync("1111111111", Day, Day);
        Assert.Equal(asyncRows.Select(row => row.ProcedureId), sync.Select(row => row.ProcedureId));
        Assert.Single(sync);
    }
    [Fact]
    public async Task LatestSavedBlankCorrectionDoesNotResurrectOriginalData()
    {
        var log = await _context.ProcedureLogs.FindAsync(2);
        log!.Indications = "";
        await _context.SaveChangesAsync();
        var row = Assert.Single(await _service.GetProceduresBySurgeonAsync("1111111111", Day, Day));
        Assert.Equal("", row.Indications);
        Assert.Equal("Latest procedure", row.ProcedurePerformed);
    }
    [Fact]
    public async Task SavePersistsCorrectionsAndComplicationWithoutOverwritingSourceValues()
    {
        var dto = Assert.Single(await _service.GetProceduresBySurgeonAsync("1111111111", Day, Day));
        dto.Indications = " Corrected "; dto.ProcedurePerformed = ""; dto.Complication_Description = " Example complication ";
        await _service.UpdateProcedureAsync(dto);
        _context.ChangeTracker.Clear();
        var saved = Assert.Single(await _service.GetProceduresBySurgeonAsync("1111111111", Day, Day));
        Assert.Equal("Corrected", saved.Indications);
        Assert.Equal("", saved.ProcedurePerformed);
        Assert.Equal("Example complication", saved.Complication_Description);
        Assert.True(saved.HasComplication);
        Assert.Equal("Original", saved.OriginalValues.Indications);
        Assert.Equal("Original procedure", saved.OriginalValues.ProcedurePerformed);
        Assert.Equal(3, await _context.ProcedureLogs.CountAsync());
    }
    [Fact]
    public async Task ClearingComplicationRemovesItAndSupportsLaterRecreation()
    {
        var dto = Assert.Single(await _service.GetProceduresBySurgeonAsync("1111111111", Day, Day));
        dto.Complication_Description = "Example"; await _service.UpdateProcedureAsync(dto);
        dto.Complication_Description = " "; await _service.UpdateProcedureAsync(dto);
        Assert.Equal(0, await _context.Complications.CountAsync());
        dto.Complication_Description = "New example"; await _service.UpdateProcedureAsync(dto);
        Assert.Equal(1, await _context.Complications.CountAsync());
    }
    [Fact]
    public async Task SaveForProcedureWithoutLogCreatesOne()
    {
        await _service.UpdateProcedureAsync(new ProcedureDto { ProcedureId = 4, Indications = "New correction" });
        var log = await _context.ProcedureLogs.SingleAsync(log => log.ProcedureId == 4);
        Assert.Equal("1111111111", log.SurgeonNpi);
        Assert.Equal("New correction", log.Indications);
    }
    [Fact]
    public async Task InvalidRequestsFailExplicitly()
    {
        Assert.Throws<ArgumentException>(() => _service.GetProcedures(" ", Day, Day));
        Assert.Throws<ArgumentException>(() => _service.GetProcedures("1111111111", Day.AddDays(1), Day));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.UpdateProcedureAsync(null!));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateProcedureAsync(new ProcedureDto { ProcedureId = 999 }));
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateProcedureAsync(new ProcedureDto { ProcedureId = 1, Indications = new string('x', 1025) }));
    }
    [Fact]
    public async Task AllProcedureQueryExcludesDeletedRows()
        => Assert.Equal(3, (await _service.GetProceduresAsync()).Count);
    [Fact]
    public void SqlServerModelMatchesExistingMigrationSnapshot()
    {
        using var context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=UnusedTestModel;Trusted_Connection=True;TrustServerCertificate=True").Options);
        Assert.False(context.Database.HasPendingModelChanges());
    }
    public void Dispose() { _context.Dispose(); _connection.Dispose(); }
}
