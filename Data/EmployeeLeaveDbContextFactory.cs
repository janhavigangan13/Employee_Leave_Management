using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EmployeeLeaveManagement.Data
{
    public class EmployeeLeaveDbContextFactory
        : IDesignTimeDbContextFactory<EmployeeLeaveDbContext>
    {
        public EmployeeLeaveDbContext CreateDbContext(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<EmployeeLeaveDbContext>();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("DefaultConnection string is missing.");
            }

            optionsBuilder.UseSqlServer(connectionString);

            return new EmployeeLeaveDbContext(optionsBuilder.Options);
        }
    }
}
