using System.ComponentModel.DataAnnotations;
namespace SurgeonQualityDashboard.Core.Model;
public class Surgeon : BaseEntity
{
    [StringLength(10)]
    public required string Npi { get; set; }
    [StringLength(1024)]
    public string FirstName { get; set; } = String.Empty;
    [StringLength(1024)]
    public string LastName { get; set; } = String.Empty;
    public string FullName => $"{FirstName} {LastName}";
    [StringLength(256)]
    public required string NetworkId { get; set; } //(Unique-specify in BaseEntity (sql thing) )
    
    // navigation keys
    public ICollection<Procedure> Procedures { get; set; } = new List<Procedure>();
}



//Think about having speciality attribute, enum??