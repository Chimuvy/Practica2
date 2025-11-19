using System.ComponentModel.DataAnnotations;

namespace Practica4_ChanganaAlexis.Models
{
    public class Curso
    {
        [Key]
        [StringLength(10)]
        public string CodCurso { get; set; }

        [StringLength(10)]
        public string nomCurso { get; set; }

        public virtual ICollection<Detalle_Ficha> Detalle_Fichas { get; set; }
    }
}
