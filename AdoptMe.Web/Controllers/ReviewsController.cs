using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AdoptMe.Data;
using AdoptMe.Data.Models;

namespace AdoptMe.Web.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly AdoptMeContext _context;

        public ReviewsController(AdoptMeContext context)
        {
            _context = context;
        }

        // GET: Reviews
        public async Task<IActionResult> Index()
        {
            var adoptMeContext = _context.Reviews.Include(r => r.Adopter).Include(r => r.Shelter);
            return View(await adoptMeContext.ToListAsync());
        }

        // GET: Reviews/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews
                .Include(r => r.Adopter)
                .Include(r => r.Shelter)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // GET: Reviews/Create
        public IActionResult Create()
        {
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email");
            ViewData["ShelterId"] = new SelectList(_context.Shelters, "Id", "Address");
            return View();
        }

        // POST: Reviews/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AdopterId,ShelterId,Rating,Comment,Date")] Review review)
        {
            if (ModelState.IsValid)
            {
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", review.AdopterId);
            ViewData["ShelterId"] = new SelectList(_context.Shelters, "Id", "Address", review.ShelterId);
            return View(review);
        }

        // GET: Reviews/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", review.AdopterId);
            ViewData["ShelterId"] = new SelectList(_context.Shelters, "Id", "Address", review.ShelterId);
            return View(review);
        }

        // POST: Reviews/Edit
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdopterId,ShelterId,Rating,Comment,Date")] Review review)
        {
            if (id != review.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReviewExists(review.Id))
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
            ViewData["AdopterId"] = new SelectList(_context.Users, "Id", "Email", review.AdopterId);
            ViewData["ShelterId"] = new SelectList(_context.Shelters, "Id", "Address", review.ShelterId);
            return View(review);
        }

        // GET: Reviews/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviews
                .Include(r => r.Adopter)
                .Include(r => r.Shelter)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // POST: Reviews/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }
    }
}
