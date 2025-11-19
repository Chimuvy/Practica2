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
    public class FichasController : Controller
    {
        private readonly MatriculaContext _context;

        public FichasController(MatriculaContext context)
        {
            _context = context;
        }

        // GET: Fichas
        public async Task<IActionResult> Index()
        {
            var matriculaContext = _context.Fichas.Include(f => f.Alumno).Include(f => f.Carrera);
            return View(await matriculaContext.ToListAsync());
        }

        // GET: Fichas/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ficha = await _context.Fichas
                .Include(f => f.Alumno)
                .Include(f => f.Carrera)
                .FirstOrDefaultAsync(m => m.NroFicha == id);
            if (ficha == null)
            {
                return NotFound();
            }

            return View(ficha);
        }

        // GET: Fichas/Create
        public IActionResult Create()
        {
            ViewData["codAlumno"] = new SelectList(_context.Alumnos, "codAlumno", "nomAlumno");
            ViewData["codCarrera"] = new SelectList(_context.Carreras, "codCarrera", "nomCarrera");
            return View();
        }

        // POST: Fichas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NroFicha,codCarrera,codAlumno,Fecha,Modulo,Observaciones")] Ficha ficha)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ficha);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["codAlumno"] = new SelectList(_context.Alumnos, "codAlumno", "nomAlumno", ficha.codAlumno);
            ViewData["codCarrera"] = new SelectList(_context.Carreras, "codCarrera", "nomCarrera", ficha.codCarrera);
            return View(ficha);
        }

        // GET: Fichas/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ficha = await _context.Fichas.FindAsync(id);
            if (ficha == null)
            {
                return NotFound();
            }
            ViewData["codAlumno"] = new SelectList(_context.Alumnos, "codAlumno", "nomAlumno", ficha.codAlumno);
            ViewData["codCarrera"] = new SelectList(_context.Carreras, "codCarrera", "nomCarrera", ficha.codCarrera);
            return View(ficha);
        }

        // POST: Fichas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("NroFicha,codCarrera,codAlumno,Fecha,Modulo,Observaciones")] Ficha ficha)
        {
            if (id != ficha.NroFicha)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ficha);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FichaExists(ficha.NroFicha))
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
            ViewData["codAlumno"] = new SelectList(_context.Alumnos, "codAlumno", "nomAlumno", ficha.codAlumno);
            ViewData["codCarrera"] = new SelectList(_context.Carreras, "codCarrera", "nomCarrera", ficha.codCarrera);
            return View(ficha);
        }

        // GET: Fichas/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ficha = await _context.Fichas
                .Include(f => f.Alumno)
                .Include(f => f.Carrera)
                .FirstOrDefaultAsync(m => m.NroFicha == id);
            if (ficha == null)
            {
                return NotFound();
            }

            return View(ficha);
        }

        // POST: Fichas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var ficha = await _context.Fichas.FindAsync(id);
            _context.Fichas.Remove(ficha);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FichaExists(short id)
        {
            return _context.Fichas.Any(e => e.NroFicha == id);
        }
    }
}
