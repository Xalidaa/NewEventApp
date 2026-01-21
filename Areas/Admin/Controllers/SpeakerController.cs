using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewEventApp.Areas.Admin.ViewModels.Speaker;
using NewEventApp.DAL.Contexts;
using NewEventApp.Models;
using NewEventApp.Utilities.Enums;
using NewEventApp.Utilities.Extensions;

namespace NewEventApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SpeakerController : Controller
    {


        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SpeakerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Speaker> speakers = await _context.Speakers.ToListAsync();
            return View(speakers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateSpeakerVM createSpeakerVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            if (!createSpeakerVM.ImageFile.ValidateType("image/"))
            {
                ModelState.AddModelError("ImageFile", "Must be an image");
                return View();
            }

            if (createSpeakerVM.ImageFile.ValidateSize(FileSize.MB, 2))
            {
                ModelState.AddModelError("ImageFile", "Must be less than 2MB");
                return View();
            }

            Speaker speaker = new Speaker()
            {
                FullName = createSpeakerVM.FullName,
                Designation = createSpeakerVM.Designation,
                Image = await createSpeakerVM.ImageFile.CreateFile(_env.WebRootPath, "assets", "images")
            };

            await _context.Speakers.AddAsync(speaker);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Speaker speaker = await _context.Speakers.FirstOrDefaultAsync(s => s.Id == id);
            if (speaker == null)
            {
                return NotFound();
            }
            UpdateSpeakerVM updateSpeakerVM = new UpdateSpeakerVM()
            {
                FullName = speaker.FullName,
                Designation = speaker.Designation,
                Image = speaker.Image,
            };
            return View(updateSpeakerVM);
        }

        [HttpPost]

        public async Task<IActionResult> Update(int id, UpdateSpeakerVM updateSpeakerVM)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Speaker speaker = await _context.Speakers.FirstOrDefaultAsync(s => s.Id == id);
            if (speaker == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(updateSpeakerVM);
            }
            if (updateSpeakerVM.ImageFile != null)
            {
                if (!updateSpeakerVM.ImageFile.ValidateType("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Must be an image");
                    return View();
                }

                if (updateSpeakerVM.ImageFile.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError("ImageFile", "Must be less than 2MB");
                    return View();
                }
                string filename = await updateSpeakerVM.ImageFile.CreateFile(_env.WebRootPath, "assets", "images");
                speaker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                speaker.Image = filename;
            }
            speaker.FullName = updateSpeakerVM.FullName;
            speaker.Designation = updateSpeakerVM.Designation;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Speaker speaker = await _context.Speakers.FirstOrDefaultAsync(s => s.Id == id);
            if (speaker == null)
            {
                return NotFound();
            }

            speaker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Speakers.Remove(speaker);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
