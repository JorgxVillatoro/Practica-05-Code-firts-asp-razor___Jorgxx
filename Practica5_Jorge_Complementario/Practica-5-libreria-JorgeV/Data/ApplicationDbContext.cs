using Microsoft.EntityFrameworkCore;
using Practica_5_libreria_JorgeV.Models;

namespace Practica_5_libreria_JorgeV.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Libreria> Librerias { get; set; }

        // --- AQUÍ AGREGAMOS LAS TABLAS DEL RETO COMPLEMENTARIO ---
        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}