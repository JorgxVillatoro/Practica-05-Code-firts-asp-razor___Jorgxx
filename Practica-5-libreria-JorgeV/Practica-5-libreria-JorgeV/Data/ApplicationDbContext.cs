using Microsoft.EntityFrameworkCore;
using Practica_5_libreria_JorgeV.Models;

namespace Practica_5_libreria_JorgeV.Data
{
    // Ojo aquí: es obligatorio el ": DbContext" para que herede las funciones de BD
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Libreria> Librerias { get; set; }
    }
}