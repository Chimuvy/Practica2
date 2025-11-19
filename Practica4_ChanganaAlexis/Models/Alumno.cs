using System.ComponentModel.DataAnnotations;

namespace Practica4_ChanganaAlexis.Models
{
    public class Alumno
    {
        [Key]
        public int codAlumno { get; set; }

        [StringLength(20)]
        public string nomAlumno { get; set; }

        public virtual ICollection<Ficha> Fichas { get; set; }
    }
}
