using System.ComponentModel.DataAnnotations;

public class ServiceType
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; } = null!;
}