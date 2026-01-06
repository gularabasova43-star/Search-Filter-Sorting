using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplication2.Areas.Admin.ViewModels.CategoryVMs;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Category> categories = await _context.Categories.OrderByDescending(m => m.Id).Where(m => !m.IsDeleted).ToListAsync();

            IEnumerable<GetAllCategoryVM> getAllCategoryVMs = categories.Select(m =>
            new GetAllCategoryVM()
            {
                Id = m.Id,
                Name = m.Name

            });
            return View(getAllCategoryVMs);
        }
        // foreach(var item in categories)
        //{
        //    getAllCategoryVMs.Add(new GetAllCategoryVM
        //    {
        //        Name = item.Name
        //    });
        //}
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(CreateCategoryVM request)
        {
            if (!ModelState.IsValid) return View();
            //var dbName= await _context.Categories.FirstOrDefaultAsync(m => m.Id==6);
            //string ctName = dbName.Name.ToLower().Trim();
            //string newName= category.Name.ToLower().Trim();
            bool isExist = await _context.Categories.AnyAsync(m => m.Name.ToLower().Trim() == request.Name.ToLower().Trim());
            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movcuddir");
                return View();
            }
            Category newcategory = new()
            {
                Name = request.Name,
            };

            await _context.Categories.AddAsync(newcategory);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return BadRequest();
            Category category = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (category == null) return NotFound();

            DetailCategoryVM detailCategoryVM = new()
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(detailCategoryVM);
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            Category category = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (category == null) return NotFound();

            UpdateCategoryVM updateCategoryVM = new()
            {

                Name = category.Name
            };

            return View(updateCategoryVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateCategoryVM request)
        {
            if (id == null) return BadRequest();
            if (!ModelState.IsValid) return View();
            Category category = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (category == null) return NotFound();
            bool isExist = await _context.Categories.AnyAsync(m => m.Name.ToLower().Trim() == request.Name.ToLower().Trim() && m.Id != id);
            if (isExist)
            {
                ModelState.AddModelError("Name", "Bu adda movcuddir");
                return View();
            }
             category.Name = request.Name;

            //Category updateCategory = new()
            //{
            //         Id = category.Id,
            //    Name = request.Name
            //};

           // _context.Categories.Update(updateCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
            Category category = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (category == null) return NotFound();
            //category.IsDeleted = true;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}