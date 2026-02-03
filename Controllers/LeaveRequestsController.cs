using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.DTOs.LeaveRequest;
using EmployeeLeaveManagement.Models;
using EmployeeLeaveManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly LeaveService _leaveService;

        public LeaveRequestsController(LeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest(CreateLeaveRequestDto dto)
        {
            await _leaveService.CreateLeaveRequestAsync(dto);
            return Ok("Leave request created successfully");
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
    }
}
