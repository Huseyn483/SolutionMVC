using Bilet10_MVC.DAL;
using Bilet10_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet10_MVC.Controllers
{
    public class HomeController : Controller
    {
        private SolutionDbContext _context { get; }
        public HomeController(SolutionDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Solution> Huseyn = _context.solutions.Where(t=>!t.IsDeleted).ToList(); 
            return View(Huseyn);
        }
    }
}
