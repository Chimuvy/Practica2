using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica4_ChanganaAlexis.Models
{
    public class Ficha
    {
        [Key]
        public short NroFicha { get; set; }

        [StringLength(10)]
        public string codCarrera { get; set; }

        public int codAlumno { get; set; }

        public DateTime Fecha { get; set; }

        [StringLength(20)]
        public string Modulo { get; set; }

        [StringLength(18)]
        public string Observaciones { get; set; }

        [ForeignKey("codCarrera")]
        public virtual Carrera Carrera { get; set; }

        [ForeignKey("codAlumno")]
        public virtual Alumno Alumno { get; set; }

        public virtual ICollection<Detalle_Ficha> Detalle_Fichas { get; set; }
    }
}
