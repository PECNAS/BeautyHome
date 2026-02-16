using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
	public class Review
	{
		public int Id { get; set; }

		[Required]
		public int ClientId { get; set; }
		public Client Client { get; set; } = null!;

		[Required]
		public int MasterId { get; set; }
		public Master Master { get; set; } = null!;

		[Required]
		public int MasterServiceId { get; set; }
		public MasterService MasterService { get; set; } = null!;

		[Required]
		public DateTime Date { get; set; } = DateTime.UtcNow;

		public string? Comment { get; set; }

		[Required]
		[Range(1, 5)]
		public int Rating { get; set; }
	}
}
