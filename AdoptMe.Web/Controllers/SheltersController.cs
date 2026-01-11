using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdoptMe.Data;
using AdoptMe.Data.Models;
using Microsoft.AspNetCore.Authorization; 

namespace AdoptMe.Web.Controllers
{
    [Authorize]
    public class SheltersController : Controller
    {
        private readonly AdoptMeContext _context;

        public SheltersController(AdoptMeContext context)
        {
            _context = context;
        }

        // GET: Shelters
        public async Task<IActionResult> Index()
        {
            var adoptMeContext = _context.Shelters.Include(s => s.User);
            return View(await adoptMeContext.ToListAsync());
        }

        // GET: Shelters/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var shelter = await _context.Shelters
                .Include(s => s.User)
                .Include(s => s.Animals) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (shelter == null) return NotFound();

            return View(shelter);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Email");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Name,Address,ContactInfo,UserId")] Shelter shelter)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shelter);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Email", shelter.UserId);
            return View(shelter);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var shelter = await _context.Shelters.FindAsync(id);
            if (shelter == null) return NotFound();

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Email", shelter.UserId);
            return View(shelter);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address,ContactInfo,UserId")] Shelter shelter)
        {
            if (id != shelter.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shelter);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShelterExists(shelter.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Email", shelter.UserId);
            return View(shelter);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var shelter = await _context.Shelters
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (shelter == null) return NotFound();

            return View(shelter);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shelter = await _context.Shelters.FindAsync(id);
            if (shelter != null)
            {
                _context.Shelters.Remove(shelter);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ShelterExists(int id)
        {
            return _context.Shelters.Any(e => e.Id == id);
        }
    }
}