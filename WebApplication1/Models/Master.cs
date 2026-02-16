using System.ComponentModel.DataAnnotations;

public class Master
{
	public int Id { get; set; }

	[Required]
	[StringLength(255)]
	public string Login { get; set; } = null!;

	[Required]
	[StringLength(255)]
	public string PasswordHash { get; set; } = null!;

	[Required]
	[StringLength(255)]
	public string FullName { get; set; } = null!;

	[Required]
	[StringLength(20)]
	public string Phone { get; set; } = null!;

	[Required]
	[StringLength(255)]
	public string Region { get; set; } = null!;

	[Range(0.00, 5.00)]
	public decimal? Rating { get; set; }

	[StringLength(255)]
	public string? Specialization { get; set; }

	[StringLength(255)]
	public string? Experience { get; set; }

	[StringLength(255)]
	public string? Education { get; set; }

	public string? Description { get; set; }
}