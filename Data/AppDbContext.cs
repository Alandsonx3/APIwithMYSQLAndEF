using createAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace createAPI.Data
{
    public class AppDbContext : DbContext
    {
        // Método de criação do dbContext direto do entity framework
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }
        // Criação do banco através do método DbSet buscando de models pré montado 
        public DbSet<Tarefas> Tarefas { get; set; }
    }
}