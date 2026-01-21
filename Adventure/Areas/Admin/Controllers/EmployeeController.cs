using Adventure.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Adventure.Model;
using AspNetCoreGeneratedDocument;
using Microsoft.EntityFrameworkCore;
using Adventure.Utilities.FileUpload;
using Adventure.ViewModels.Employee;

namespace Adventure.Areas.Admin.Controllers
{
    [Area("Admin")]/*
    [Authorize(Roles = "Admin")]*/
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        public EmployeeController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task< IActionResult> Index()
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

            Employee employee = new()
            {
                Name = vm.Name,
                ImgPath=image,
                CategoryId=vm.CategoryId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            UpdateEmployeeVM vm = new()
            {
                Id = employee.Id,
                Name = employee.Name,
                ImgPath = employee.ImgPath,
                CategoryId = employee.CategoryId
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
            var employee = await _context.Employees.FindAsync(vm.Id);
            if (employee == null) return NotFound();

            employee.Name = vm.Name;
            employee.CategoryId = vm.CategoryId;

            if (vm.File != null)
            {
                employee.ImgPath = await vm.File.SaveImage(_env, "Upload/Employee");


            }
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
