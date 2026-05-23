using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Controllers
{
    [Authorize(Roles = "Admin,HR")]
    public class AdminController : Controller
    {
        private readonly EmployeeLeaveDbContext _context;

        public AdminController(EmployeeLeaveDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var employees = await _context.Employees.ToListAsync();
            var pendingRequests = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Where(l => l.Status == "Pending")
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                Employees = employees,
                PendingRequests = pendingRequests
            };

            return View("AdminDashboard", model);
        }
        [HttpPost]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = "Approved";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Leave request approved!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int id)
        {
            var request = await _context.LeaveRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = "Rejected";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Leave request rejected!";
            return RedirectToAction("Dashboard");
        }
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> AllRequests()
        {
            var allRequests = await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .ToListAsync();

            return View("AllRequests", allRequests);
        }

        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Employees()
        {
            var employees = await _context.Employees.ToListAsync();
            return View("Employees", employees);
        }
    }
}
