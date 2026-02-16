using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class CatalogController : Controller
	{
		public AppDbContext db;

		public CatalogController(AppDbContext db)
		{
			this.db = db;
		}

		public IActionResult Index()
		{
			List<Master> masters = db.Masters.ToList();
			ViewBag.Masters = masters;

			List<decimal> prices = new List<decimal>();
			foreach (Master master in masters)
			{
				decimal min_price = db.MasterServices.Where(ms => ms.Master == master).Min(ms => ms.Cost);
				prices.Add(min_price);
			}
			ViewBag.prices = prices;

			return View();
		}

		[HttpGet]
		public IActionResult Detail(int master_id)
		{
			Master master = db.Masters.FirstOrDefault(m => m.Id == master_id);
			ViewBag.master = master;

			int completed = db.Bookings.Where(b => b.MasterService.Master == master && b.Status == "completed").Count();
			ViewBag.completed = completed;

			List<MasterService> services = db.MasterServices.Where(ms => ms.Master == master).ToList();
			ViewBag.services = services;
			return View();
		}
	}
}
