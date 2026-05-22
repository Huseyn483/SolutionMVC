using Bilet10_MVC.Areas.ViewModels;
using Bilet10_MVC.DAL;
using Bilet10_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet10_MVC.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class MemberController : Controller
    {
        private SolutionDbContext _context { get; }
        public MemberController(SolutionDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.solutions.Where(t => !t.IsDeleted));
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid)
            {
                return View(createVM);
            }

            Solution solutions = new Solution
            {
                PhotoUrl = createVM.PhotoUrl,
                Title = createVM.Title,
                Description = createVM.Description,
                IsDeleted = false
            };
            _context.solutions.AddAsync(solutions);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Update(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Solution example = _context.solutions.Where(t => !t.IsDeleted).FirstOrDefault(t => t.Id == id);
            if (example == null)
            {
                return NotFound();
            }
            return View(example);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Update(int? id,Solution solution)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Solution example = _context.solutions.Where(t => !t.IsDeleted).FirstOrDefault(t => t.Id == id);
            if (example == null)
            {
                return NotFound();
            }
            example.Title = solution.Title;
            if (_context.solutions.Any(t => t.Title == example.Title))
            {
                ModelState.AddModelError("title", "basliq yaz olsunda");
                return View();
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {

            if (id == null)
            {
                return BadRequest();
            }
            Solution numune = _context.solutions.Where(t => !t.IsDeleted).FirstOrDefault(t => t.Id == id);
            if (numune== null)
            {
                return NotFound();
            }
            numune.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
