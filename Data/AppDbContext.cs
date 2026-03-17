using Microsoft.EntityFrameworkCore;

namespace projetoIntegrador.API.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<projetoIntegrador.API.Models.Clientes> Clientes { get; set; }
         public DbSet<projetointegrador.API.Model.Endereco> Endereco { get; set; }


    }

}
