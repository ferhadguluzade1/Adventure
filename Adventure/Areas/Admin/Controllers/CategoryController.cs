using Adventure.DAL;
using Adventure.Model;
using Adventure.Utilities.FileUpload;
using Adventure.ViewModels.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Adventure.Areas.Admin.Controllers
{
    [Area("Admin")]/*
    [Authorize(Roles = "Admin")]*/
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        public CategoryController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Include(e => e.Category).ToListAsync();

            return View(employees);
        }
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            string image = await vm.File.SaveImage(_env, "Upload/Employee");

            Category category = new()
            {
                Name = vm.Name,
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            UpdateEmployeeVM vm = new()
            {
                Id = category.Id,
                Name = category.Name,
            };
            ViewBag.Categories = _context.Categories.ToList();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var category = await _context.Categories.FindAsync(vm.Id);
            if (category == null) return NotFound();

            category.Name = vm.Name;

            
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
