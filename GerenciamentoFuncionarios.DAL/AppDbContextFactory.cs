using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace GerenciamentoFuncionarios.DAL
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Caminho do projeto web onde está o appsettings.json
            var projectPath = @"C:\Users\MeuChapa\Desktop\acb_system\GerenciamentoFuncionarios";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(projectPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("A connection string 'DefaultConnection' não foi encontrada.");

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("GerenciamentoFuncionarios.DAL"));

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
