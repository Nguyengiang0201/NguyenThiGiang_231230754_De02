using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenThiGiang_231230754_de02.Models;

namespace NguyenThiGiang_231230754_de02.Controllers
{
    public class HvtCatalogsController : Controller
    {
        private readonly NguyenThiGiang231230754De02Context _context;

        public HvtCatalogsController(NguyenThiGiang231230754De02Context context)
        {
            _context = context;
        }

        // GET: HvtCatalogs
        public async Task<IActionResult> NTGIndex()
        {
            return View(await _context.HvtCatalogs.ToListAsync());
        }

        // GET: HvtCatalogs/Details/5
        public async Task<IActionResult> NTGDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hvtCatalog = await _context.HvtCatalogs
                .FirstOrDefaultAsync(m => m.HvtId == id);
            if (hvtCatalog == null)
            {
                return NotFound();
            }

            return View(hvtCatalog);
        }

        // GET: HvtCatalogs/Create
        public IActionResult NTGCreate()
        {
            return View();
        }

        // POST: HvtCatalogs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NTGCreate([Bind("HvtId,HvtCateName,HvtCatePrice,HvtCateQty,HvtPicture,HvtCateActive")] HvtCatalog hvtCatalog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hvtCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(NTGIndex));
            }
            return View(hvtCatalog);
        }

        // GET: HvtCatalogs/Edit/5
        public async Task<IActionResult> NTGEdit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hvtCatalog = await _context.HvtCatalogs.FindAsync(id);
            if (hvtCatalog == null)
            {
                return NotFound();
            }
            return View(hvtCatalog);
        }

        // POST: HvtCatalogs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NTGEdit(int id, [Bind("HvtId,HvtCateName,HvtCatePrice,HvtCateQty,HvtPicture,HvtCateActive")] HvtCatalog hvtCatalog)
        {
            if (id != hvtCatalog.HvtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hvtCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HvtCatalogExists(hvtCatalog.HvtId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(NTGIndex));
            }
            return View(hvtCatalog);
        }

        // GET: HvtCatalogs/Delete/5
        public async Task<IActionResult> NTGDelete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hvtCatalog = await _context.HvtCatalogs
                .FirstOrDefaultAsync(m => m.HvtId == id);
            if (hvtCatalog == null)
            {
                return NotFound();
            }

            return View(hvtCatalog);
        }

        // POST: HvtCatalogs/Delete/5
        [HttpPost, ActionName("NTGDeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NTGDeleteConfirmed(int id)
        {
            var hvtCatalog = await _context.HvtCatalogs.FindAsync(id);
            if (hvtCatalog != null)
            {
                _context.HvtCatalogs.Remove(hvtCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NTGIndex));
        }

        private bool HvtCatalogExists(int id)
        {
            return _context.HvtCatalogs.Any(e => e.HvtId == id);
        }
    }
}
