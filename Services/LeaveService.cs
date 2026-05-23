using EmployeeLeaveManagement.Data;
using EmployeeLeaveManagement.DTOs.LeaveRequest;
using EmployeeLeaveManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagement.Services
{
    public class LeaveService
    {
        private readonly EmployeeLeaveDbContext _context;

        public LeaveService(EmployeeLeaveDbContext context)
        {
            _context = context;
        }

        public async Task CreateLeaveRequestAsync(CreateLeaveRequestDto dto)
        {
            if (!dto.FromDate.HasValue || !dto.ToDate.HasValue)
                 throw new Exception("Both dates are required");

            var employee = await _context.Employees.FindAsync(dto.EmployeeId);
            if (employee == null)
                throw new Exception("Employee not found");
           var hasOverlap = await _context.LeaveRequests.AnyAsync(lr =>
                lr.EmployeeId == dto.EmployeeId &&
                lr.Status != "Rejected" &&
                lr.StartDate <= dto.ToDate.Value &&
                lr.EndDate >= dto.FromDate.Value
            );

            if (hasOverlap)
                throw new Exception("Leave overlaps with existing leave");

            if ((dto.ToDate.Value - dto.FromDate.Value).Days + 1 > 5)
                throw new Exception("Cannot apply more than 5 days leave at once");

           var leaveRequest = new LeaveRequest
                {
                    EmployeeId = dto.EmployeeId.Value,
                    LeaveTypeId = dto.LeaveTypeId,
                    StartDate = dto.FromDate.Value,
                    EndDate = dto.ToDate.Value,
                    Status = "Pending"
                };

            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLeaveStatusAsync(int id, string status)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (status != "Approved" && status != "Rejected")
                throw new Exception("Invalid status");

            if (leaveRequest == null)
                throw new Exception("Leave request not found");

            if (leaveRequest.Status != "Pending")
                throw new Exception("Only pending leaves can be updated");

            leaveRequest.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task<List<LeaveRequestResponseDto>> GetAllAsync()
        {
            return await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Select(l => new LeaveRequestResponseDto
                {
                    Id = l.LeaveRequestId,
                    EmployeeName = l.Employee.FullName,
                    LeaveType = l.LeaveType.Name,
                    FromDate = l.StartDate,
                    ToDate = l.EndDate,
                    Status = l.Status
                })
                .ToListAsync();
        }

        public async Task<object> GetLeaveBalanceAsync(int employeeId)
        {
            var usedLeaves = await _context.LeaveRequests
                .Where(l => l.EmployeeId == employeeId && l.Status == "Approved")
                .SumAsync(l => EF.Functions.DateDiffDay(l.StartDate, l.EndDate) + 1);

            return new
            {
                UsedLeaves = usedLeaves,
                RemainingLeaves = 20 - usedLeaves
            };
        }

        public async Task DeleteAsync(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
                throw new Exception("Leave request not found");

            // Optional: enforce business rule (only pending can be deleted)
            if (leaveRequest.Status != "Pending")
                throw new Exception("Only pending leave requests can be deleted");

            _context.LeaveRequests.Remove(leaveRequest);
            await _context.SaveChangesAsync();
        }
        public async Task<LeaveRequest> GetByIdAsync(int id)
        {
            return await _context.LeaveRequests
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.LeaveRequestId == id);
        }
        public async Task<List<LeaveType>> GetLeaveTypesAsync()
        {
            return await _context.LeaveTypes.ToListAsync();
        }
    }
}
