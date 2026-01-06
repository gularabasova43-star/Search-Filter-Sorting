using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Areas.Admin.ViewModels.CategoryVMs;
using WebApplication2.Areas.Admin.ViewModels.SliderVMs;
using WebApplication2.Data;
using WebApplication2.Helpers;
using WebApplication2.Models;

namespace WebApplication2.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Slider> sliders = await _context.Sliders.Where(m => !m.IsDeleted).ToListAsync();

            IEnumerable<GetAllSliderVM> getAllSliderVMs = sliders.Select(m =>
         new GetAllSliderVM()
         {
             Id = m.Id,
             Image = m.Image

         });

            return View(getAllSliderVMs);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSliderVM request)
        {

            //   if(!ModelState.IsValid)
            //       return View();

            //   if (!request.Photo.CheckFileType("image/"))
            //   { 

            //      ModelState.AddModelError("Photo", "Sekil  tipi olmalidir");
            //       return View();
            //   }

            //   if (request.Photo.CheckFileSize(2000))
            //   {
            //       ModelState.AddModelError("Photo", "Sekil olcusu max 2MB olmalidir");
            //       return View();
            //   }

            //   string fileName = request.Photo.GenerateFileName();

            //   string path = _env.WebRootPath.GetFilePath("img",fileName);

            //request.Photo.SaveFile(path);

            //   Slider newslider = new()
            //   {
            //       Image = fileName
            //   };

            //   await _context.Sliders.AddAsync(newslider);
            //   await _context.SaveChangesAsync();
            //   return RedirectToAction(nameof(Index));
            foreach (var photo in request.Photos)
            {
                if (!photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError("Photos", "Sekil tipi olmalidir");
                    return View(request);
                }

                if (photo.CheckFileSize(2000))
                {
                    ModelState.AddModelError("Photos", "Sekil olcusu max 2MB olmalidir");
                    return View(request);
                }

                string fileName = photo.GenerateFileName();
                string path = _env.WebRootPath.GetFilePath("img", fileName);

                photo.SaveFile(path);

                Slider slider = new()
                {
                    Image = fileName
                };

                await _context.Sliders.AddAsync(slider);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ///
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return BadRequest();

            Slider? slider = await _context.Sliders
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (slider == null) return NotFound();

            DetailSliderVM detailSliderVM = new()
            {
                
                Image = slider.Image,
               
            };

            return View(detailSliderVM);
        }


        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            Slider? slider = await _context.Sliders.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (slider == null) return NotFound();
            UpdateSliderVM updateSliderVM = new()
            {
                Image = slider.Image
            };
            return View(updateSliderVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateSliderVM request)
        {
            if (id == null) return BadRequest();

            Slider? slider = await _context.Sliders.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (slider == null) return NotFound();

            if (request.Photo != null)
            {
                if (!request.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError("Photo", "Sekil  tipi olmalidir");
                    request.Image = slider.Image;
                    return View(request);
                }


                if (request.Photo.CheckFileSize(2000))
                {
                    ModelState.AddModelError("Photo", "Sekil olcusu max 2MB olmalidir");
                    request.Image = slider.Image;
                    return View(request);
                }
                string oldPath = _env.WebRootPath.GetFilePath("img", slider.Image);
                oldPath.DeleteFile();

                string fileName = request.Photo.GenerateFileName();

                string newPath = _env.WebRootPath.GetFilePath("img", fileName);

                request.Photo.SaveFile(newPath);

                slider.Image = fileName;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
            Slider? slider = await _context.Sliders.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (slider == null) return NotFound();

            string path = _env.WebRootPath.GetFilePath("img", slider.Image);

           path.DeleteFile();
           _context.Sliders.Remove(slider);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
      
    }
}
