using Microsoft.EntityFrameworkCore;

namespace Practica4_ChanganaAlexis.Models
{
    public class MatriculaContext : DbContext
    {
        public MatriculaContext(DbContextOptions<MatriculaContext> options)
            : base(options)
        {
        }

        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Ficha> Fichas { get; set; }
        public DbSet<Detalle_Ficha> Detalle_Fichas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Detalle_Ficha>()
                .HasKey(df => new { df.CodCurso, df.NroFicha });
        }
    }
}
