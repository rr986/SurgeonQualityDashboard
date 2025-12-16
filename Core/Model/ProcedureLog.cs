using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SurgeonQualityDashboard.Core.Model;

public class ProcedureLog : BaseEntity
{
    [Required]
    [ForeignKey("Procedure")]
    public int ProcedureId { get; set; }
    [StringLength(10)]
    public string SurgeonNpi { get; set; } = string.Empty;
    [StringLength(1024)]
    public string Indications { get; set; } = string.Empty;
    [StringLength(1024)]
    public string ProcedurePerformed { get; set; } = string.Empty;


    // Navigation property
    public Procedure? Procedures { get; set; }

}