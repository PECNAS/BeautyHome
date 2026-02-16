using System.ComponentModel.DataAnnotations;

public class Booking
{
	public int Id { get; set; }

	[Required]
	public int ClientId { get; set; }
	public Client Client { get; set; } = null!;

	[Required]
	public int MasterServiceId { get; set; }
	public MasterService MasterService { get; set; } = null!;

	[Required]
	public string Status { get; set; } = null!; // "pending", "confirmed", "completed", "cancelled"

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}