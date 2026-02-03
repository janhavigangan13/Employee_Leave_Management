namespace EmployeeLeaveManagement.Models
{
    public class ApplicationUser
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = null!; // Employee / HR
    }
}
