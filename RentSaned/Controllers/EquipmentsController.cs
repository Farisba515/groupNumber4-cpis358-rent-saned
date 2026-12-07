using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentSaned.Data;
using RentSaned.Models;

namespace RentSaned.Controllers
{
    public class EquipmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // check if the logged in user is one of the admins (Session)
        private bool IsAdmin()
        {
            var email = HttpContext.Session.GetString("email");
            if (email == "faris515@gmail.com" || email == "abdullah515@gmail.com")
            {
                return true;
            }
            return false;
        }

        // GET: Equipments
        public async Task<IActionResult> Index()
        {
            ViewBag.isAdmin = IsAdmin();
            return _context.Equipment != null ?
                        View(await _context.Equipment.ToListAsync()) :
                        Problem("Entity set 'ApplicationDbContext.Equipment'  is null.");
        }

        // GET: Equipments/SearchForm
        public async Task<IActionResult> SearchForm()
        {
            return View();
        }

        // POST: Equipments/ShowSearchFormResult
        public async Task<IActionResult> ShowSearchFormResult(String SearchEquipment)
        {
            if (SearchEquipment == null)
            {
                SearchEquipment = "";
            }

            ViewBag.isAdmin = IsAdmin();

            return _context.Equipment != null ?
                        View("Index", await _context.Equipment.Where(j => j.name.Contains(SearchEquipment) || j.category.Contains(SearchEquipment)).ToListAsync()) :
                        Problem("Entity set 'ApplicationDbContext.Equipment'  is null.");
        }

        // GET: Equipments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Equipment == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment
                .FirstOrDefaultAsync(m => m.id == id);
            if (equipment == null)
            {
                return NotFound();
            }

            ViewBag.isAdmin = IsAdmin();
            return View(equipment);
        }

        // GET: Equipments/Create
        public IActionResult Create()
        {
            // only the admins can add a new item (Session)
            if (IsAdmin() == false)
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        // POST: Equipments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,name,category,dayPrice,weekPrice,monthPrice")] Equipment equipment)
        {
            if (IsAdmin() == false)
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                _context.Add(equipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(equipment);
        }

        // GET: Equipments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            // only the admins can edit an item (Session)
            if (IsAdmin() == false)
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null || _context.Equipment == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null)
            {
                return NotFound();
            }
            return View(equipment);
        }

        // POST: Equipments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,name,category,dayPrice,weekPrice,monthPrice")] Equipment equipment)
        {
            if (IsAdmin() == false)
            {
                return RedirectToAction("Login", "Home");
            }

            if (id != equipment.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentExists(equipment.id))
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
            return View(equipment);
        }

        // GET: Equipments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            // only the admins can delete an item (Session)
            if (IsAdmin() == false)
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null || _context.Equipment == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment
                .FirstOrDefaultAsync(m => m.id == id);
            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: Equipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (IsAdmin() == false)
            {
                return RedirectToAction("Login", "Home");
            }

            if (_context.Equipment == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Equipment'  is null.");
            }
            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment != null)
            {
                _context.Equipment.Remove(equipment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentExists(int id)
        {
            return (_context.Equipment?.Any(e => e.id == id)).GetValueOrDefault();
        }
    }
}
