using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeLeaveManagement.ViewModels;
using EmployeeLeaveManagement.DTOs.LeaveRequest;

namespace EmployeeLeaveManagement.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly EmployeeLeaveDbContext _context;

        public EmployeeController(EmployeeLeaveDbContext context)
        {
            _context = context;
        }

       
        public async Task<IActionResult> Dashboard()
        {
            var username = User.Identity?.Name;

            // Step 1: Find the ApplicationUser by Username
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            Console.WriteLine(User.Identity?.Name);
            Console.WriteLine(User.IsInRole("Employee"));
            if (user == null)
                return NotFound("User not found");

            // Step 2: Find the Employee linked to that UserId
            var employee = await _context.Employees
                .Include(e => e.LeaveRequests)
                .ThenInclude(l => l.LeaveType)
                .FirstOrDefaultAsync(e => e.UserId == user.Id);

            if (employee == null)
                return NotFound("Employee not found");

            // Step 3: Calculate leave balance
            var balance = employee.TotalLeavesAllowed -
                          employee.LeaveRequests.Where(l => l.Status == "Approved")
                          .Sum(l => (l.EndDate - l.StartDate).Days + 1);

             var leaveTypes = await _context.LeaveTypes.ToListAsync();

            var vm = new EmployeeDashboardViewModel
            {
                Employee = employee,
                LeaveBalance = balance,
                ApplyLeave = new ApplyLeaveViewModel
                {
                    LeaveRequest = new CreateLeaveRequestDto
                    {
                        EmployeeId = employee.EmployeeId
                    },
                    LeaveTypes = leaveTypes
                }
            };

            return View("EmployeeDashboard", vm);
        }
    }
}
