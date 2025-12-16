using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SurgeonQualityDashboard.Core.Model;

public class Complication : BaseEntity
{
    [Required]
    [ForeignKey("Procedure")]
    public int ProcedureId { get; set; }
    [StringLength(4000)]
    public string Description { get; set; } = string.Empty;


    // Navigation property
    public required Procedure Procedure { get; set; }

}