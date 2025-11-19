using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Practica4_ChanganaAlexis.Models;

namespace Practica4_ChanganaAlexis.Controllers
{
    public class Detalle_FichaController : Controller
    {
        private readonly MatriculaContext _context;

        public Detalle_FichaController(MatriculaContext context)
        {
            _context = context;
        }

        // GET: Detalle_Ficha
        public async Task<IActionResult> Index()
        {
            var matriculaContext = _context.Detalle_Fichas.Include(d => d.Curso).Include(d => d.Ficha);
            return View(await matriculaContext.ToListAsync());
        }

        // GET: Detalle_Ficha/Details/5
        public async Task<IActionResult> Details(string codCurso, short? nroFicha)
        {
            if (codCurso == null || nroFicha == null)
            {
                return NotFound();
            }

            var detalle_Ficha = await _context.Detalle_Fichas
                .Include(d => d.Curso)
                .Include(d => d.Ficha)
                .FirstOrDefaultAsync(m => m.CodCurso == codCurso && m.NroFicha == nroFicha);
            if (detalle_Ficha == null)
            {
                return NotFound();
            }

            return View(detalle_Ficha);
        }

        // GET: Detalle_Ficha/Create
        public IActionResult Create()
        {
            ViewData["CodCurso"] = new SelectList(_context.Cursos, "CodCurso", "nomCurso");
            ViewData["NroFicha"] = new SelectList(_context.Fichas, "NroFicha", "NroFicha");
            return View();
        }

        // POST: Detalle_Ficha/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CodCurso,NroFicha,mesAcademico")] Detalle_Ficha detalle_Ficha)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalle_Ficha);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CodCurso"] = new SelectList(_context.Cursos, "CodCurso", "nomCurso", detalle_Ficha.CodCurso);
            ViewData["NroFicha"] = new SelectList(_context.Fichas, "NroFicha", "NroFicha", detalle_Ficha.NroFicha);
            return View(detalle_Ficha);
        }

        // GET: Detalle_Ficha/Edit/5
        public async Task<IActionResult> Edit(string codCurso, short? nroFicha)
        {
            if (codCurso == null || nroFicha == null)
            {
                return NotFound();
            }

            var detalle_Ficha = await _context.Detalle_Fichas.FindAsync(codCurso, nroFicha);
            if (detalle_Ficha == null)
            {
                return NotFound();
            }
            ViewData["CodCurso"] = new SelectList(_context.Cursos, "CodCurso", "nomCurso", detalle_Ficha.CodCurso);
            ViewData["NroFicha"] = new SelectList(_context.Fichas, "NroFicha", "NroFicha", detalle_Ficha.NroFicha);
            return View(detalle_Ficha);
        }

        // POST: Detalle_Ficha/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string codCurso, short nroFicha, [Bind("CodCurso,NroFicha,mesAcademico")] Detalle_Ficha detalle_Ficha)
        {
            if (codCurso != detalle_Ficha.CodCurso || nroFicha != detalle_Ficha.NroFicha)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalle_Ficha);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Detalle_FichaExists(detalle_Ficha.CodCurso, detalle_Ficha.NroFicha))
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
            ViewData["CodCurso"] = new SelectList(_context.Cursos, "CodCurso", "nomCurso", detalle_Ficha.CodCurso);
            ViewData["NroFicha"] = new SelectList(_context.Fichas, "NroFicha", "NroFicha", detalle_Ficha.NroFicha);
            return View(detalle_Ficha);
        }

        // GET: Detalle_Ficha/Delete/5
        public async Task<IActionResult> Delete(string codCurso, short? nroFicha)
        {
            if (codCurso == null || nroFicha == null)
            {
                return NotFound();
            }

            var detalle_Ficha = await _context.Detalle_Fichas
                .Include(d => d.Curso)
                .Include(d => d.Ficha)
                .FirstOrDefaultAsync(m => m.CodCurso == codCurso && m.NroFicha == nroFicha);
            if (detalle_Ficha == null)
            {
                return NotFound();
            }

            return View(detalle_Ficha);
        }

        // POST: Detalle_Ficha/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string codCurso, short nroFicha)
        {
            var detalle_Ficha = await _context.Detalle_Fichas.FindAsync(codCurso, nroFicha);
            _context.Detalle_Fichas.Remove(detalle_Ficha);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Detalle_FichaExists(string codCurso, short nroFicha)
        {
            return _context.Detalle_Fichas.Any(e => e.CodCurso == codCurso && e.NroFicha == nroFicha);
        }
    }
}
