using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SurgeonQualityDashboard.Core.Model;
public class Procedure :  BaseEntity
{
    [Required]
    [ForeignKey("Surgeon")]
    [StringLength(10)]
    public string SurgeonNpi { get; set; } = string.Empty;
    [StringLength(1024)]
    public string Specialty { get; set; } = string.Empty;
    [StringLength(1024)]
    public string Indications { get; set; } = string.Empty;
    [StringLength(1024)]
    public string ProcedurePerformed { get; set; } = string.Empty;
    public DateTime ProcedureDate { get; set; }

    
    // Navigation property
    public required ICollection<ProcedureLog> ProcedureLogs { get; set; }

    public Surgeon Surgeon { get; set; } = default!;

    public required Complication Complication { get; set; }


}