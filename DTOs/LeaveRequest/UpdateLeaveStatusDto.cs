using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagement.DTOs.LeaveRequest
{
    public class UpdateLeaveStatusDto
    {
        [Required]
        public string Status { get; set; } // Approved or Rejected
    }
}
