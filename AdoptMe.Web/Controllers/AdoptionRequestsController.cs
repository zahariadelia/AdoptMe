using AdoptMe.Data;
using AdoptMe.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdoptMe.Web.Controllers
{
    public class AdoptionRequestsController : Controller
    {
        private readonly AdoptMeContext _context;

        public AdoptionRequestsController(AdoptMeContext context)
        {
            _context = context;
        }

        // GET: AdoptionRequests
        [Authorize]
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var allRequests = _context.AdoptionRequests
                    .Include(a => a.Adopter)
                    .Include(a => a.Animal);
                return View(await allRequests.ToListAsync());
            }
            else
            {
                var userId = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name)?.Id;
                var userRequests = _context.AdoptionRequests
                    .Include(a => a.Animal)
                    .Where(a => a.AdopterId == userId);
                return View(await userRequests.ToListAsync());
            }
        }

        // GET: AdoptionRequests/Details/
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adoptionRequest = await _context.AdoptionRequests
                .Include(a => a.Adopter)
                .Include(a => a.Animal)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adoptionRequest == null)
            {
                return NotFound();
            }

            return View(adoptionRequest);
        }

        // GET: AdoptionRequests/Create
        [Authorize]
        public IActionResult Create(int? animalId)
        {
            var userId = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name)?.Id;

            var request = new AdoptionRequest
            {
                AnimalId = animalId ?? 0,
                AdopterId = userId ?? "",
                Date = DateTime.Now,
                Status = "Pending"
            };

            ViewData["AnimalId"] = new SelectList(_context.Animals, "Id", "Name", animalId);
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", userId);

            return View(request);
        }

        // POST: AdoptionRequests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AnimalId,AdopterId,Status,Date")] AdoptionRequest adoptionRequest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(adoptionRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", adoptionRequest.AdopterId);
            ViewData["AnimalId"] = new SelectList(_context.Animals, "Id", "Breed", adoptionRequest.AnimalId);
            return View(adoptionRequest);
        }

        // GET: AdoptionRequests/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adoptionRequest = await _context.AdoptionRequests.FindAsync(id);
            if (adoptionRequest == null)
            {
                return NotFound();
            }
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", adoptionRequest.AdopterId);
            ViewData["AnimalId"] = new SelectList(_context.Animals, "Id", "Breed", adoptionRequest.AnimalId);
            return View(adoptionRequest);
        }

        // POST: AdoptionRequests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AnimalId,AdopterId,Status,Date")] AdoptionRequest adoptionRequest)
        {
            if (id != adoptionRequest.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(adoptionRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdoptionRequestExists(adoptionRequest.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", adoptionRequest.AdopterId);
            ViewData["AnimalId"] = new SelectList(_context.Animals, "Id", "Breed", adoptionRequest.AnimalId);
            return View(adoptionRequest);
        }

        // GET: AdoptionRequests/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adoptionRequest = await _context.AdoptionRequests
                .Include(a => a.Adopter)
                .Include(a => a.Animal)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (adoptionRequest == null)
            {
                return NotFound();
            }

            return View(adoptionRequest);
        }

        // POST: AdoptionRequests/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var adoptionRequest = await _context.AdoptionRequests.FindAsync(id);
            if (adoptionRequest != null)
            {
                _context.AdoptionRequests.Remove(adoptionRequest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdoptionRequestExists(int id)
        {
            return _context.AdoptionRequests.Any(e => e.Id == id);
        }
        // POST: AdoptionRequests/Approve
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.AdoptionRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = "Aprobată"; //
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: AdoptionRequests/Reject
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.AdoptionRequests.FindAsync(id);
            if (request != null)
            {
                request.Status = "Respinsă"; //
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
