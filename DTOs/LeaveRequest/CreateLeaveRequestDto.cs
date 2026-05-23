using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagement.DTOs.LeaveRequest
{
    public class CreateLeaveRequestDto
    {
        public int? EmployeeId { get; set; }

        public int LeaveTypeId { get; set; }

    public DateTime? FromDate { get; set; }
         
    public DateTime? ToDate { get; set; }
    }
}

// public class DateGreaterThanAttribute : ValidationAttribute
// {
//     private readonly string _comparisonProperty;

//     public DateGreaterThanAttribute(string comparisonProperty)
//     {
//         _comparisonProperty = comparisonProperty;
//     }

//     protected override ValidationResult IsValid(object value, ValidationContext validationContext)
//     {
//         if (value == null)
//             return ValidationResult.Success;

//         var currentValue = (DateTime?)value;
//         var property = validationContext.ObjectType.GetProperty(_comparisonProperty);
//         var comparisonValue = (DateTime?)property.GetValue(validationContext.ObjectInstance);

//         if (!comparisonValue.HasValue)
//             return ValidationResult.Success;

//        if (currentValue < comparisonValue) // only fail if strictly earlier
//     return new ValidationResult(ErrorMessage);

//         return ValidationResult.Success;
//     }
// }

//  public class CurrentOrFutureMonthAttribute : ValidationAttribute
// {
//     protected override ValidationResult IsValid(object value, ValidationContext validationContext)
//     {
//         if (value is DateTime date)
//         {
//             var now = DateTime.Now;
//             // Only allow dates in current month or later
//             if (date.Year < now.Year || (date.Year == now.Year && date.Month < now.Month))
//             {
//                 return new ValidationResult("Date must be in the current month or later.");
//             }
//         }
//         return ValidationResult.Success;
//     }
// }