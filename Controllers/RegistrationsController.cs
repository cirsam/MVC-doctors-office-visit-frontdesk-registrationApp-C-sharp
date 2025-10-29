using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using registrationApp.Data;
using registrationApp.Models;
using registrationApp.Models.buttontemplates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace registrationApp.Controllers
{
    public class RegistrationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Registrations1
        public async Task<IActionResult> Index()
        {
            return View(await _context.Registrations.ToListAsync());
        }

        // GET: Registrations1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations
                .FirstOrDefaultAsync(m => m.RregistratonIds == id);
            if (registration == null)
            {
                return NotFound();
            }

            return View(registration);
        }

        // GET: Registrations1/Create
        public async Task<IActionResult> Create()
        {


            var model = new Registration();

            model.SelectedRegistrationTypeId=0;


            //model.RegistrationTypesViewModel.Add(new RegistrationtypsViewModel() { RegistrationTypeId = 1, RregistrationTypeName = "name" });
            List<RegistrationsListItem> _registrationsListItemModel = new List<RegistrationsListItem>();
            List<RegistrationsListItemsOptions> _registrationsListItemsOptions = new List<RegistrationsListItemsOptions>();
            {

            }
            ;
            var _UserId = User.Identity.GetUserId();
            var _regtypes = await _context.RegstrationTypes.ToListAsync();
            foreach (var item in _regtypes)
            {

                _registrationsListItemModel.Add(new RegistrationsListItem() { RegistrationsListItemId = item.RegistrationTypeId, displayText = item.RegistrationTypeName });
            }
            foreach (var item in _regtypes)
            {
            }
            _registrationsListItemsOptions.Add(new RegistrationsListItemsOptions() { RegistrationsListItemsOptionsId = 1, displayText = "yes" });
            _registrationsListItemsOptions.Add(new RegistrationsListItemsOptions() { RegistrationsListItemsOptionsId = 0, displayText = "no" });
            

            model.UserId = _UserId;

            model.RegistrationsListItemModel = _registrationsListItemModel;
            model.RegistrationsListOptionsModel = _registrationsListItemsOptions;

            return View(model);
        }

        // POST: Registrations1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RregistratonIds,UserId,SelectedRegistrationTypeId,VisitTime,NextVisitDate,FirstName,LastName,EmailAddress,PhoneNumber,Notes,emailconcernt,Phoneconcernt,Privacyconcernt")] Registration registration)
        {
            //ModelState.Clear();
            if (ModelState.IsValid)
            {
                _context.Add(registration);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(registration);
        }

        // GET: Registrations1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            //var model = new Registration();

           // model.SelectedRegistrationTypeId = 0;


            //model.RegistrationTypesViewModel.Add(new RegistrationtypsViewModel() { RegistrationTypeId = 1, RregistrationTypeName = "name" });
            List<RegistrationsListItem> _registrationsListItemModel = new List<RegistrationsListItem>();
            List<RegistrationsListItemsOptions> _registrationsListItemsOptions = new List<RegistrationsListItemsOptions>();
            {

            }
            ;
            var _UserId = User.Identity.GetUserId();
            var _regtypes = await _context.RegstrationTypes.ToListAsync();
            foreach (var item in _regtypes)
            {

                _registrationsListItemModel.Add(new RegistrationsListItem() { RegistrationsListItemId = item.RegistrationTypeId, displayText = item.RegistrationTypeName });
            }
            foreach (var item in _regtypes)
            {
            }
            _registrationsListItemsOptions.Add(new RegistrationsListItemsOptions() { RegistrationsListItemsOptionsId = 1, displayText = "yes" });
            _registrationsListItemsOptions.Add(new RegistrationsListItemsOptions() { RegistrationsListItemsOptionsId = 0, displayText = "no" });
            

           // model.UserId = _UserId;

            //model.RegistrationsListItemModel = _registrationsListItemModel;
           // model.RegistrationsListOptionsModel = _registrationsListItemsOptions;


            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations.FindAsync(id);
            
            if (registration == null)
            {
                return NotFound();
            }
            registration.UserId = _UserId;

            registration.RegistrationsListItemModel = _registrationsListItemModel;
            registration.RegistrationsListOptionsModel = _registrationsListItemsOptions;

            return View(registration);
        }

        // POST: Registrations1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RregistratonIds,UserId,SelectedRegistrationTypeId,VisitTime,NextVisitDate,FirstName,LastName,EmailAddress,PhoneNumber,Notes,emailconcernt,Phoneconcernt,Privacyconcernt")] Registration registration)
        {
            if (id != registration.RregistratonIds)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(registration);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegistrationExists(registration.RregistratonIds))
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
            return View(registration);
        }

        // GET: Registrations1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations
                .FirstOrDefaultAsync(m => m.RregistratonIds == id);
            if (registration == null)
            {
                return NotFound();
            }

            return View(registration);
        }

        // POST: Registrations1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);
            if (registration != null)
            {
                _context.Registrations.Remove(registration);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistrationExists(int id)
        {
            return _context.Registrations.Any(e => e.RregistratonIds == id);
        }
    }
}
