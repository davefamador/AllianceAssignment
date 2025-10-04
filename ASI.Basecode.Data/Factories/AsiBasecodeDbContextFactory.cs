using System.IO;
using ASI.Basecode.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ASI.Basecode.Data.Factories
{
    public class AsiBasecodeDbContextFactory : IDesignTimeDbContextFactory<AsiBasecodeDBContext>
    {
        public AsiBasecodeDBContext CreateDbContext(string[] args)
        {
            var basePath = Directory.GetCurrentDirectory();
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddJsonFile(Path.Combine(basePath, "..", "ASI.Basecode.WebApp", "appsettings.json"), optional: true, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();
            var optionsBuilder = new DbContextOptionsBuilder<AsiBasecodeDBContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString, sqlOptions => sqlOptions.CommandTimeout(120));
            return new AsiBasecodeDBContext(optionsBuilder.Options);
        }
    }
}
