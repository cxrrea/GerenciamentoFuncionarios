using GerenciamentoFuncionarios.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoFuncionarios.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Cargo> Cargos { get; set; }

        public DbSet<JornadaTrabalho> JornadasTrabalho { get; set; }

        public DbSet<Pagamento> Pagamentos { get; set; }

        public DbSet<Salario> Salarios { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
