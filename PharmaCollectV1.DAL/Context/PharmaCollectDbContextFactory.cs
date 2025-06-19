using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace PharmaCollectV1.DAL.Context
{
    public class PharmaCollectDbContextFactory : IDesignTimeDbContextFactory<PharmaCollectDbContext>
    {
        public PharmaCollectDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<PharmaCollectDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new PharmaCollectDbContext(optionsBuilder.Options);
        }
    }
} 