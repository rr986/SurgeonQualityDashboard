using System.ComponentModel.DataAnnotations.Schema;
public class ProcedureDto
{
    public int ProcedureId { get; set; }

    public string Surgeon { get; set; } = String.Empty;

    public string Specialty { get; set; } = String.Empty;

    public string Indications { get; set; } = String.Empty;

    public string ProcedurePerformed { get; set; } = String.Empty;

    public bool HasComplication { get; set; }
    
    public string Complication_Description { get; set; } = String.Empty;

    public DateTime ProcedureDate { get; set; }

    
    // Snapshot of original values
    public ProcedureRawData OriginalValues { get; set; } = new ProcedureRawData();


}
