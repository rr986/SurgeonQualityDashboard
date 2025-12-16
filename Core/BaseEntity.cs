using System.ComponentModel.DataAnnotations;
public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }
    public DateTime DateEntered { get; set; }
    public DateTime? DateUpdated { get; set; }
    [StringLength(256)]
    public string? AddedBy { get; set; }
    [StringLength(256)]
    public string? UpdatedBy { get; set; }
    public bool Deleted { get; set; } = false;

}
