namespace EmployeeLeaveManagement.Models
{
    public class LeaveType
    {
        public int LeaveTypeId { get; set; }

        public string Name { get; set; } // Sick, Casual, Paid

        public int MaxAllowedDays { get; set; }
    }
}
