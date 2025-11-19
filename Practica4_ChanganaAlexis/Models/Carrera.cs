using System.ComponentModel.DataAnnotations;

namespace Practica4_ChanganaAlexis.Models
{
    public class Carrera
    {
        [Key]
        [StringLength(10)]
        public string codCarrera { get; set; }

        [StringLength(20)]
        public string nomCarrera { get; set; }

        public virtual ICollection<Ficha> Fichas { get; set; }
    }
}
