using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagement.DTOs.LeaveRequest
{
    public class CreateLeaveRequestDto
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public int LeaveTypeId { get; set; }
        [Required]
        public DateTime FromDate { get; set; }
        [Required]
        public DateTime ToDate { get; set; }
    }
}
