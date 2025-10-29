using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using registrationApp.Data;

namespace registrationApp.Controllers
{
    public class RegistrationTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrationTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RegistrationTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.RegstrationTypes.ToListAsync());
        }

        // GET: RegistrationTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationType = await _context.RegstrationTypes
                .FirstOrDefaultAsync(m => m.RegistrationTypeId == id);
            if (registrationType == null)
            {
                return NotFound();
            }

            return View(registrationType);
        }

        // GET: RegistrationTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RegistrationTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RegistrationTypeId,UserId,RegistrationTypeName,RegistrationTypeDescription")] RegistrationType registrationType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(registrationType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(registrationType);
        }

        // GET: RegistrationTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationType = await _context.RegstrationTypes.FindAsync(id);
            if (registrationType == null)
            {
                return NotFound();
            }
            return View(registrationType);
        }

        // POST: RegistrationTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RegistrationTypeId,UserId,RegistrationTypeName,RegistrationTypeDescription")] RegistrationType registrationType)
        {
            if (id != registrationType.RegistrationTypeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(registrationType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegistrationTypeExists(registrationType.RegistrationTypeId))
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
            return View(registrationType);
        }

        // GET: RegistrationTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationType = await _context.RegstrationTypes
                .FirstOrDefaultAsync(m => m.RegistrationTypeId == id);
            if (registrationType == null)
            {
                return NotFound();
            }

            return View(registrationType);
        }

        // POST: RegistrationTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registrationType = await _context.RegstrationTypes.FindAsync(id);
            if (registrationType != null)
            {
                _context.RegstrationTypes.Remove(registrationType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistrationTypeExists(int id)
        {
            return _context.RegstrationTypes.Any(e => e.RegistrationTypeId == id);
        }
    }
}
