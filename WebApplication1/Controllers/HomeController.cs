using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class HomeController : Controller
	{
        public AppDbContext db;

        public HomeController(AppDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
		{
            List<Master> masters =  db.Masters.ToList();
			ViewBag.Masters = masters;
			return View();
		}
	}
}
