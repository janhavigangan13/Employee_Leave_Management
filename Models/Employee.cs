namespace EmployeeLeaveManagement.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public int UserId { get; set; }   // LINK TO ApplicationUser

        public string EmployeeCode { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime DateOfJoining { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; }

        public int TotalLeavesAllowed { get; set; } = 20;

        public string Role { get; set; }

    }
}
