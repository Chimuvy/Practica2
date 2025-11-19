using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica4_ChanganaAlexis.Models;

namespace Practica4_ChanganaAlexis.Controllers
{
    public class ConsultaController : Controller
    {
        private readonly MatriculaContext _context;

        public ConsultaController(MatriculaContext context)
        {
            _context = context;
        }

        // GET: Consulta/DetalleMatricula
        public async Task<IActionResult> DetalleMatricula()
        {
            var fichas = await _context.Fichas
                .Include(f => f.Alumno)
                .Include(f => f.Carrera)
                .Select(f => new DetalleMatriculaViewModel
                {
                    codAlumno = f.codAlumno,
                    nomAlumno = f.Alumno.nomAlumno,
                    codCarrera = f.codCarrera,
                    NroFicha = f.NroFicha,
                    Fecha = f.Fecha
                })
                .ToListAsync();

            return View(fichas);
        }

        // GET: Consulta/CursosPorAlumno
        public async Task<IActionResult> CursosPorAlumno(int? codAlumno)
        {
            if (codAlumno == null)
            {
                return View(new ConsultaCursosAlumnoViewModel());
            }

            var alumno = await _context.Alumnos
                .Include(a => a.Fichas)
                    .ThenInclude(f => f.Carrera)
                .Include(a => a.Fichas)
                    .ThenInclude(f => f.Detalle_Fichas)
                        .ThenInclude(df => df.Curso)
                .FirstOrDefaultAsync(a => a.codAlumno == codAlumno);

            if (alumno == null)
            {
                return View(new ConsultaCursosAlumnoViewModel());
            }

            var viewModel = new ConsultaCursosAlumnoViewModel
            {
                codAlumno = alumno.codAlumno,
                nomAlumno = alumno.nomAlumno,
                nomCarrera = alumno.Fichas.FirstOrDefault()?.Carrera.nomCarrera,
                CursosMatriculados = alumno.Fichas
                    .SelectMany(f => f.Detalle_Fichas)
                    .Select(df => df.Curso)
                    .Distinct()
            };

            return View(viewModel);
        }
    }
}
