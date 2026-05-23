using EmployeeLeaveManagement.Models;
namespace EmployeeLeaveManagement.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        public Employee Employee { get; set; }
        public int LeaveBalance { get; set; }
        public ApplyLeaveViewModel ApplyLeave { get; set; }
    }
}
