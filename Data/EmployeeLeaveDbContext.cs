using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.Models;
namespace EmployeeLeaveManagement.Data
{
    public class EmployeeLeaveDbContext : DbContext
    {
        public EmployeeLeaveDbContext(DbContextOptions<EmployeeLeaveDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<ApplicationUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<ApplicationUser>().HasData(
            //    new ApplicationUser
            //    {
            //        Id = 1,
            //        Username = "hruser",
            //        PasswordHash = "password", // demo only
            //        Role = "HR"
            //    },
            //    new ApplicationUser
            //    {
            //        Id = 2,
            //        Username = "empuser",
            //        PasswordHash = "password",
            //        Role = "Employee"
            //    }
            //);
        }
    }
}
