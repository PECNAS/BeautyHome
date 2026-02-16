using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
	public class UserController : Controller
	{
		AppDbContext db;
		public UserController(AppDbContext db)
		{
			this.db = db;
		}

		async public Task<IActionResult> Index()
		{
			var client = db.Clients.FirstOrDefault(u => u.Login == User.Identity.Name);
			if (client == null)
			{
				await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
				return RedirectToAction("Login", "User");

			}

			return Redirect("/User/Profile");
		}

		[HttpGet]
		public IActionResult Favorites()
		{
			Client client = db.Clients.FirstOrDefault(u => u.Login == User.Identity.Name);
			if (client == null)
			{
				TempData["error"] = "Вы не авторизованы в системе!";
				return RedirectToAction("Login", "User");
			}

			
			return View();
		}

		[HttpGet]
		public IActionResult Login()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Login(string Login, string Password)
		{
			String error;
			LoginModel model = new LoginModel();
			model.Login = Login;
			model.Password = Password;

			if (ModelState.IsValid)
			{
				Client client = await db.Clients.FirstOrDefaultAsync(u => u.Login == model.Login);
				if (client != null)
				{
					if (client.VerifyPassword(model.Password))
					{
						await Authenticate(model.Login); // аутентификация
						ViewBag.authorized = true;
						return RedirectToAction("Index", "Home");
					}
				}

				client = await db.Clients.FirstOrDefaultAsync(u => u.Login == model.Login);
				if (client != null) error = "Неверный пароль!";
				else error = "Пользователь с именем " + model.Login + " не найден";

				//ModelState.AddModelError("Email", error);
				ViewBag.error_message = error;
			}
			ViewBag.IsValid = false;
			return View("", model);
		}

		[HttpGet]
		public IActionResult Registration()
		{
			return View("~/Views/Home/Index.cshtml");
		}

		/*[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Registration(string Password, string Email, string PhoneNumber, string Name)
		{
			RegModel model = new RegModel();
			model.PhoneNumber = PhoneNumber;
			model.Name = Name;
			model.Password = Password;
			model.Email = Email;

			if (ModelState.IsValid)
			{
				User user = await db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
				if (user == null)
				{
					// добавляем пользователя в бд
					db.Users.Add(
						new User
						{
							Email = model.Email,
							Password = Models.User.HashPassword(model.Password),
							PhoneNumber = model.PhoneNumber,
							Name = model.Name
						});
					await db.SaveChangesAsync();

					await Authenticate(model.Email); // аутентификация

					return RedirectToAction("Index", "Home");
				}
				else
				{
					string error = "";

					user = await db.Users.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
					if (user != null) error = "Номер телефона уже занят";

					user = await db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
					if (user != null) error = "Почта уже занята";

					//ModelState.AddModelError("Email", error);
					ViewBag.error_message = error;
				}
			}
			ViewBag.IsValid = false;
			return View("~/Views/Home/Index.cshtml", model);
		}*/


		public async Task<IActionResult> Logout()
		{
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
			return RedirectToAction("Index", "Home");
		}

		private async Task Authenticate(string userName)
		{
			// создаем один claim
			var claims = new List<Claim>
			{
				new Claim(ClaimsIdentity.DefaultNameClaimType, userName)
			};
			// создаем объект ClaimsIdentity
			ClaimsIdentity id = new ClaimsIdentity(claims, "ApplicationCookie", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
			// установка аутентификационных куки
			await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
		}
	}
}
