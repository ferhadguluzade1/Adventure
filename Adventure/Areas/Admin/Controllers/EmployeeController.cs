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
        public IActionResult Index()
        {
            var employee = _context.Employees.Include(x=>x.Category).ToList();
            return View(employee);
        }
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVM vm)
        {
            ViewBag.Categories = _context.Categories.ToList();
            
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(vm);
            }

            if (vm == null)
            {
                ModelState.AddModelError("","");
                return View();
            }

            if (vm.File != null)
            {
                if (!vm.File.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("", "Please choose file which content type is image");
                    return View();
                }
                if (vm.File.Length >= 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "Please choose maximum 2mb file");
                    return View();
                }
            }

            string image = await vm.File.SaveImage(_env, "Upload/Employee");

            Category category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == vm.CategoryId);
            Employee employee = new()
            {
                Name = vm.Name,
                ImgPath = image,/*
                CategoryId = vm.CategoryId,*/
                Category = category
            };

            await _context.Employees.AddAsync(employee);
            await  _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            Employee employee = _context.Employees.FirstOrDefault(x=>x.Id==id);
            
            UpdateEmployeeVM vm = new()
            {
                Id = employee.Id,
                Name = employee.Name,
                ImgPath = employee.ImgPath,/*
                CategoryId = employee.CategoryId*/
            };
           
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVM vm)
        {
            ViewBag.Categories = _context.Categories.ToList();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(vm);
            }

            if (vm == null)
            {
                ModelState.AddModelError("", "");
                return View();
            }

            if (vm.File != null)
            {
                if (!vm.File.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("", "Please choose file which content type is image");
                    return View();
                }
                if (vm.File.Length >= 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "Please choose maximum 2mb file");
                    return View();
                }
            }

            Employee existEmployee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == vm.Id);
            Category category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == vm.CategoryId);

            if (existEmployee == null)
            {
                ModelState.AddModelError("", "There is not employee like that id");
                return View();

            }

          
            
            existEmployee.Name = vm.Name;/*
            existEmployee.CategoryId = vm.CategoryId;*/
            existEmployee.Category = category;
            existEmployee.ImgPath = vm.ImgPath;
            if (vm.File != null)
            {
                var image = await vm.File.SaveImage(_env, "Upload/Employee");
                existEmployee.ImgPath = image;

            }
            else
            {
                existEmployee.ImgPath = vm.ImgPath;
            }

                _context.SaveChangesAsync();
      

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Employee employee = _context.Employees.FirstOrDefault(e=>e.Id==id);
           

            _context.Employees.Remove(employee);

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
