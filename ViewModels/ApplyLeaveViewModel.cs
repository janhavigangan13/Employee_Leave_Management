using EmployeeLeaveManagement.Models;
using EmployeeLeaveManagement.DTOs.LeaveRequest;
namespace EmployeeLeaveManagement.ViewModels
{
    public class ApplyLeaveViewModel
    {
        public CreateLeaveRequestDto LeaveRequest { get; set; }
        public List<LeaveType> LeaveTypes { get; set; }
    }
}
