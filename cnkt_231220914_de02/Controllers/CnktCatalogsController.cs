using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using cnkt_231220914_de02.Models;

namespace cnkt_231220914_de02.Controllers
{
    public class CnktCatalogsController : Controller
    {
        private readonly ChuNguyenKhanhThien231220914De02Context _context;

        public CnktCatalogsController(ChuNguyenKhanhThien231220914De02Context context)
        {
            _context = context;
        }

        // GET: CnktCatalogs
        public async Task<IActionResult> Index()
        {
            return View(await _context.CnktCatalogs.ToListAsync());
        }

        // GET: CnktCatalogs/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cnktCatalog = await _context.CnktCatalogs
                .FirstOrDefaultAsync(m => m.CnktId == id);
            if (cnktCatalog == null)
            {
                return NotFound();
            }

            return View(cnktCatalog);
        }

        // GET: CnktCatalogs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CnktCatalogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CnktId,CnktCateName,CnktCatePrice,CnktCateQty,CnktPicture,CnktCateActive")] CnktCatalog cnktCatalog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cnktCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cnktCatalog);
        }

        // GET: CnktCatalogs/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cnktCatalog = await _context.CnktCatalogs.FindAsync(id);
            if (cnktCatalog == null)
            {
                return NotFound();
            }
            return View(cnktCatalog);
        }

        // POST: CnktCatalogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CnktId,CnktCateName,CnktCatePrice,CnktCateQty,CnktPicture,CnktCateActive")] CnktCatalog cnktCatalog)
        {
            if (id != cnktCatalog.CnktId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cnktCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CnktCatalogExists(cnktCatalog.CnktId))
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
            return View(cnktCatalog);
        }

        // GET: CnktCatalogs/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cnktCatalog = await _context.CnktCatalogs
                .FirstOrDefaultAsync(m => m.CnktId == id);
            if (cnktCatalog == null)
            {
                return NotFound();
            }

            return View(cnktCatalog);
        }

        // POST: CnktCatalogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var cnktCatalog = await _context.CnktCatalogs.FindAsync(id);
            if (cnktCatalog != null)
            {
                _context.CnktCatalogs.Remove(cnktCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CnktCatalogExists(string id)
        {
            return _context.CnktCatalogs.Any(e => e.CnktId == id);
        }
    }
}
