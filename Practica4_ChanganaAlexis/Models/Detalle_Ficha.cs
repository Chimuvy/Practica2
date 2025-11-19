using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica4_ChanganaAlexis.Models
{
    public class Detalle_Ficha
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(10)]
        public string CodCurso { get; set; }

        [Key]
        [Column(Order = 1)]
        public short NroFicha { get; set; }

        [StringLength(20)]
        public string mesAcademico { get; set; }

        [ForeignKey("CodCurso")]
        public virtual Curso Curso { get; set; }

        [ForeignKey("NroFicha")]
        public virtual Ficha Ficha { get; set; }
    }
}
