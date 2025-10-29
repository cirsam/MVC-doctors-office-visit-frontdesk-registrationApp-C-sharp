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
    public class VisitInformationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitInformationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: VisitInformations
        public async Task<IActionResult> Index()
        {
            return View(await _context.VisitInformations.ToListAsync());
        }

        // GET: VisitInformations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitInformation = await _context.VisitInformations
                .FirstOrDefaultAsync(m => m.VisitInformationId == id);
            if (visitInformation == null)
            {
                return NotFound();
            }

            return View(visitInformation);
        }

        // GET: VisitInformations/Create
        public IActionResult Create()
        {
            var UserId = User.Identity.GetUserId();
            if (!string.IsNullOrEmpty(UserId))
            {
                ViewBag.userid = UserId;
            }

            return View();
        }

        // POST: VisitInformations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VisitInformationId,UserId,PatientId,PatientFirstName,PatientLastName,PatientAddressLine1,PatientAddressLine2,PatientPhoneNumber,PatientEmailAddress,systolicheartbeat,diastolicheartbeat,patientPulse,patientBodyTemperature,patientheight,patientBMI,patientweight,InsuranceProviderName,InsuranceProviderId,PatientInsuranceIdNumber,PatientInsurancegroupIdNumber,VisitTypeId,VisitDate,NextvisitDate,VisitNotes,visitsammarry,Medicationslist,MedicationslistCnges")] VisitInformation visitInformation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(visitInformation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(visitInformation);
        }

        // GET: VisitInformations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitInformation = await _context.VisitInformations.FindAsync(id);
            if (visitInformation == null)
            {
                return NotFound();
            }
            return View(visitInformation);
        }

        // POST: VisitInformations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VisitInformationId,UserId,PatientId,PatientFirstName,PatientLastName,PatientAddressLine1,PatientAddressLine2,PatientPhoneNumber,PatientEmailAddress,systolicheartbeat,diastolicheartbeat,patientPulse,patientBodyTemperature,patientheight,patientBMI,patientweight,InsuranceProviderName,InsuranceProviderId,PatientInsuranceIdNumber,PatientInsurancegroupIdNumber,VisitTypeId,VisitDate,NextvisitDate,VisitNotes,visitsammarry,Medicationslist,MedicationslistCnges")] VisitInformation visitInformation)
        {
            if (id != visitInformation.VisitInformationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(visitInformation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VisitInformationExists(visitInformation.VisitInformationId))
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
            return View(visitInformation);
        }

        // GET: VisitInformations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitInformation = await _context.VisitInformations
                .FirstOrDefaultAsync(m => m.VisitInformationId == id);
            if (visitInformation == null)
            {
                return NotFound();
            }

            return View(visitInformation);
        }

        // POST: VisitInformations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var visitInformation = await _context.VisitInformations.FindAsync(id);
            if (visitInformation != null)
            {
                _context.VisitInformations.Remove(visitInformation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VisitInformationExists(int id)
        {
            return _context.VisitInformations.Any(e => e.VisitInformationId == id);
        }
    }
}
