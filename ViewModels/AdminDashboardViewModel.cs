namespace EmployeeLeaveManagement.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<EmployeeLeaveManagement.Models.Employee> Employees { get; set; }
        public List<EmployeeLeaveManagement.Models.LeaveRequest> PendingRequests { get; set; }
    }
}
