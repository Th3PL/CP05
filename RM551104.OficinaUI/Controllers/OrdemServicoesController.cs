using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RM550366.Data;
using RM550366.Model;

namespace RM551104.OficinaUI.Controllers
{
    public class OrdemServicoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdemServicoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OrdemServicoes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.OrdemServico.Include(o => o.Mecanico);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: OrdemServicoes/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordemServico = await _context.OrdemServico
                .Include(o => o.Mecanico)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordemServico == null)
            {
                return NotFound();
            }

            return View(ordemServico);
        }

        // GET: OrdemServicoes/Create
        public IActionResult Create()
        {
            ViewData["MecanicoId"] = new SelectList(_context.Mecanicos, "Id", "Name");
            return View();
        }

        // POST: OrdemServicoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Inicio,PrevisaoDeEntrega,MecanicoId,Descricao")] OrdemServico ordemServico)
        {
            if (ModelState.IsValid)
            {
                ordemServico.Id = Guid.NewGuid();
                _context.Add(ordemServico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MecanicoId"] = new SelectList(_context.Mecanicos, "Id", "Name", ordemServico.MecanicoId);
            return View(ordemServico);
        }

        // GET: OrdemServicoes/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordemServico = await _context.OrdemServico.FindAsync(id);
            if (ordemServico == null)
            {
                return NotFound();
            }
            ViewData["MecanicoId"] = new SelectList(_context.Mecanicos, "Id", "Name", ordemServico.MecanicoId);
            return View(ordemServico);
        }

        // POST: OrdemServicoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Inicio,PrevisaoDeEntrega,MecanicoId,Descricao")] OrdemServico ordemServico)
        {
            if (id != ordemServico.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordemServico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdemServicoExists(ordemServico.Id))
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
            ViewData["MecanicoId"] = new SelectList(_context.Mecanicos, "Id", "Name", ordemServico.MecanicoId);
            return View(ordemServico);
        }

        // GET: OrdemServicoes/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordemServico = await _context.OrdemServico
                .Include(o => o.Mecanico)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ordemServico == null)
            {
                return NotFound();
            }

            return View(ordemServico);
        }

        // POST: OrdemServicoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var ordemServico = await _context.OrdemServico.FindAsync(id);
            if (ordemServico != null)
            {
                _context.OrdemServico.Remove(ordemServico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrdemServicoExists(Guid id)
        {
            return _context.OrdemServico.Any(e => e.Id == id);
        }
    }
}
