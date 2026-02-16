using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class MasterService
{
	public int Id { get; set; }

	[Required]
	public int MasterId { get; set; }
	public Master Master { get; set; } = null!;

	[Required]
	public int ServiceTypeId { get; set; }
	public ServiceType ServiceType { get; set; } = null!;

	[Required]
	[StringLength(255)]
	public string Name { get; set; } = null!;

	public string? Description { get; set; }

	[Required]
	[Column(TypeName = "numeric(10,2)")]
	[Range(0.00, double.MaxValue)]
	public decimal Cost { get; set; }

	[Required]
	[Range(1, 1440)] // от 1 минуты до 24 часов (1440 минут)
	public int DurationMinutes { get; set; }
}