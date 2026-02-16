using BCrypt.Net;
using DevOne.Security.Cryptography.BCrypt;
using System.ComponentModel.DataAnnotations;

public class Client
{
	public int Id { get; set; }

	[Required]
	[StringLength(255)]
	public string Login { get; set; } = null!;

	[Required]
	[StringLength(255)]
	public string PasswordHash { get; set; } = null!;

	[Required]
	[StringLength(20)]
	public string Phone { get; set; } = null!;

	[Required]
	[StringLength(255)]
	public string FullName { get; set; } = null!;

	public bool VerifyPassword(string password )
	{
		return BCryptHelper.CheckPassword(password, this.PasswordHash);
	}
}