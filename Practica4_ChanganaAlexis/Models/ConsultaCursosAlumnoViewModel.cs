using System.Collections.Generic;

namespace Practica4_ChanganaAlexis.Models
{
    public class ConsultaCursosAlumnoViewModel
    {
        public int codAlumno { get; set; }
        public string nomAlumno { get; set; }
        public string nomCarrera { get; set; }
        public IEnumerable<Curso> CursosMatriculados { get; set; }
    }
}
