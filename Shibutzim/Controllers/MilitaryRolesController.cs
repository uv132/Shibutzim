using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shibutzim.Data;

namespace Shibutzim.Controllers
{
    public class MilitaryRolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MilitaryRolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MilitaryRoles
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.MilitaryRoles.Include(m => m.Corps);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: MilitaryRoles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var militaryRole = await _context.MilitaryRoles
                .Include(m => m.Corps)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (militaryRole == null)
            {
                return NotFound();
            }

            return View(militaryRole);
        }

        // GET: MilitaryRoles/Create
        public IActionResult Create()
        {
            ViewData["CorpsId"] = new SelectList(_context.Corps, "Id", "Id");
            return View();
        }

        // POST: MilitaryRoles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RoleName,Description,MinDapar,MinYomHameaScore,CorpsId")] MilitaryRole militaryRole)
        {
            if (ModelState.IsValid)
            {
                _context.Add(militaryRole);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CorpsId"] = new SelectList(_context.Corps, "Id", "Id", militaryRole.CorpsId);
            return View(militaryRole);
        }

        // GET: MilitaryRoles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var militaryRole = await _context.MilitaryRoles.FindAsync(id);
            if (militaryRole == null)
            {
                return NotFound();
            }
            ViewData["CorpsId"] = new SelectList(_context.Corps, "Id", "Id", militaryRole.CorpsId);
            return View(militaryRole);
        }

        // POST: MilitaryRoles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RoleName,Description,MinDapar,MinYomHameaScore,CorpsId")] MilitaryRole militaryRole)
        {
            if (id != militaryRole.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(militaryRole);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MilitaryRoleExists(militaryRole.Id))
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
            ViewData["CorpsId"] = new SelectList(_context.Corps, "Id", "Id", militaryRole.CorpsId);
            return View(militaryRole);
        }

        // GET: MilitaryRoles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var militaryRole = await _context.MilitaryRoles
                .Include(m => m.Corps)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (militaryRole == null)
            {
                return NotFound();
            }

            return View(militaryRole);
        }

        // POST: MilitaryRoles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var militaryRole = await _context.MilitaryRoles.FindAsync(id);
            if (militaryRole != null)
            {
                _context.MilitaryRoles.Remove(militaryRole);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MilitaryRoleExists(int id)
        {
            return _context.MilitaryRoles.Any(e => e.Id == id);
        }
    }
}
