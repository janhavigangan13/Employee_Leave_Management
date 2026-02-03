namespace EmployeeLeaveManagement.Models
{
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }

        public int EmployeeId { get; set; }

        public int LeaveTypeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } // Pending, Approved, Rejected

        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

        public Employee Employee { get; set; }

        public LeaveType LeaveType { get; set; }

    }
}
