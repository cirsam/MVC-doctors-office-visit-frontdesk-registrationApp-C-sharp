using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using registrationApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace registrationApp.Controllers
{
    public class VisitTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: VisitTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.VisitTypes.ToListAsync());
        }

        // GET: VisitTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitType = await _context.VisitTypes
                .FirstOrDefaultAsync(m => m.VisitTypeId == id);
            if (visitType == null)
            {
                return NotFound();
            }

            return View(visitType);
        }

        // GET: VisitTypes/Create
        public IActionResult Create()
        {
            var UserId = User.Identity.GetUserId();
            if (!string.IsNullOrEmpty(UserId))
            {
                ViewBag.userid = UserId;
            }

            return View();
        }

        // POST: VisitTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VisitTypeId,UserId,VisitTpeName,VisitTypeDescription")] VisitType visitType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(visitType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(visitType);
        }

        // GET: VisitTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitType = await _context.VisitTypes.FindAsync(id);
            if (visitType == null)
            {
                return NotFound();
            }
            return View(visitType);
        }

        // POST: VisitTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VisitTypeId,UserId,VisitTpeName,VisitTypeDescription")] VisitType visitType)
        {
            if (id != visitType.VisitTypeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(visitType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VisitTypeExists(visitType.VisitTypeId))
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
            return View(visitType);
        }

        // GET: VisitTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitType = await _context.VisitTypes
                .FirstOrDefaultAsync(m => m.VisitTypeId == id);
            if (visitType == null)
            {
                return NotFound();
            }

            return View(visitType);
        }

        // POST: VisitTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var visitType = await _context.VisitTypes.FindAsync(id);
            if (visitType != null)
            {
                _context.VisitTypes.Remove(visitType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VisitTypeExists(int id)
        {
            return _context.VisitTypes.Any(e => e.VisitTypeId == id);
        }
    }
}
