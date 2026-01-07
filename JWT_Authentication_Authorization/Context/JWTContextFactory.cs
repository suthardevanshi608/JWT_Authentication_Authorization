using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace JWT_Authentication_Authorization.Context
{
    public class JWTContextFactory : IDesignTimeDbContextFactory<JWTContext>
    {
        public JWTContext CreateDbContext(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<JWTContext>();
            optionsBuilder.UseNpgsql(
                configuration.GetConnectionString("Database")
            );

            return new JWTContext(optionsBuilder.Options);
        }
    }
}
