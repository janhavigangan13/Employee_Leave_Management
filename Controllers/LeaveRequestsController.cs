using EmployeeLeaveManagement.Services;
using EmployeeLeaveManagement.DTOs.LeaveRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeLeaveManagement.ViewModels;
using EmployeeLeaveManagement.Data;
using Microsoft.EntityFrameworkCore;


namespace EmployeeLeaveManagement.Controllers
{
    // [ApiController]
    // [Route("api/[controller]")]
    public class LeaveRequestsController : Controller
    {
        private readonly LeaveService _leaveService;
        private readonly EmployeeLeaveDbContext _context;

        public LeaveRequestsController(LeaveService leaveService, EmployeeLeaveDbContext context)
        {
            _leaveService = leaveService;
            _context = context;
        }

       [HttpGet]
[Authorize(Roles = "Employee")]
public async Task<IActionResult> ApplyLeave()
{
    var leaveTypes = await _leaveService.GetLeaveTypesAsync();

    var vm = new ApplyLeaveViewModel
    {
        LeaveRequest = new CreateLeaveRequestDto
        {
            EmployeeId = GetLoggedInEmployeeId() // resolve from claims or user
        },
        LeaveTypes = leaveTypes
    };

    return View(vm);
}

  [HttpPost]
[Authorize(Roles = "Employee")]
public async Task<IActionResult> CreateLeaveRequest(ApplyLeaveViewModel vm)
{
    var dto = vm.LeaveRequest;

    var username = User.Identity.Name;
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    var employee = await _context.Employees.FirstOrDefaultAsync(e => e.UserId == user.Id);

    if (employee == null)
    {
        TempData["Error"] = "Employee not found.";
        return RedirectToAction("Dashboard", "Employee");
    }

    dto.EmployeeId = employee.EmployeeId;

    try
    {
        await _leaveService.CreateLeaveRequestAsync(dto);
        TempData["Success"] = "Leave request submitted successfully!";
    }
    catch (Exception ex)
    {
        TempData["Error"] = ex.Message;
    }

    return RedirectToAction("Dashboard", "Employee");
}


    [HttpPost]
    public async Task<IActionResult> DeleteLeaveRequest(int id)
    {
        var request = await _leaveService.GetByIdAsync(id);
        if (request == null) return NotFound();

        if (request.Status != "Pending")
        {
            TempData["Error"] = "You can only delete pending requests.";
            return RedirectToAction("Dashboard", "Employee");
        }

        await _leaveService.DeleteAsync(id);
        TempData["Success"] = "Leave request deleted successfully!";
        return RedirectToAction("Dashboard", "Employee");
    }

        [Authorize(Roles = "HR")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateLeaveStatus(int id, UpdateLeaveStatusDto dto)
        {
            await _leaveService.UpdateLeaveStatusAsync(id, dto.Status);
            return Ok("Leave status updated");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLeaveRequests()
        {
            return Ok(await _leaveService.GetAllAsync());
        }

        [HttpGet("employee/{employeeId}/balance")]
        public async Task<IActionResult> GetLeaveBalance(int employeeId)
        {
            return Ok(await _leaveService.GetLeaveBalanceAsync(employeeId));
        }

        private int GetLoggedInEmployeeId()
        {
            var username = User.Identity.Name; // this is the ApplicationUser.Username
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            var employee = _context.Employees.FirstOrDefault(e => e.UserId == user.Id);
            return employee?.EmployeeId ?? 0;
        }
    }
}