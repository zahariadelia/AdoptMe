using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdoptMe.Data;
using AdoptMe.Data.Models;
using Microsoft.AspNetCore.Authorization;

namespace AdoptMe.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly AdoptMeContext _context;
        private readonly IWebHostEnvironment _environment;

        public AnimalsController(AdoptMeContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var animals = _context.Animals.Include(a => a.Shelter);
            return View(await animals.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var animal = await _context.Animals.Include(a => a.Shelter).FirstOrDefaultAsync(m => m.Id == id);
            if (animal == null) return NotFound();
            return View(animal);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.ShelterList = new SelectList(_context.Shelters, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Animal animal, IFormFile? imageFile)
        {
            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var path = Path.Combine(_environment.WebRootPath, "images", "animals");
                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create)) { await imageFile.CopyToAsync(stream); }
                    animal.ImagePath = "/images/animals/" + fileName;
                }
                else { animal.ImagePath = "/images/animals/default.png"; }

                animal.Shelter = null!;
                _context.Animals.Add(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Eroare: " + ex.Message);
            }
            ViewBag.ShelterList = new SelectList(_context.Shelters, "Id", "Name", animal.ShelterId);
            return View(animal);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null) return NotFound();
            ViewBag.ShelterList = new SelectList(_context.Shelters, "Id", "Name", animal.ShelterId);
            return View(animal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Animal animal, IFormFile? imageFile)
        {
            if (id != animal.Id) return NotFound();

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var path = Path.Combine(_environment.WebRootPath, "images", "animals");
                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create)) { await imageFile.CopyToAsync(stream); }
                    animal.ImagePath = "/images/animals/" + fileName;
                }

                animal.Shelter = null!;
                _context.Update(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Animals.Any(e => e.Id == animal.Id)) return NotFound();
                else throw;
            }
            ViewBag.ShelterList = new SelectList(_context.Shelters, "Id", "Name", animal.ShelterId);
            return View(animal);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var animal = await _context.Animals.Include(a => a.Shelter).FirstOrDefaultAsync(m => m.Id == id);
            if (animal == null) return NotFound();
            return View(animal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal != null)
            {
                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}