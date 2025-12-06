using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeesManagement.Models
{
    public class EAttendance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public DateTime Date { get; set; }

        public bool IsPresent { get; set; }
        [Display(Name = "In Time")]
        public TimeSpan? InTime { get; set; }
        [Display(Name = "In Time")]
        public TimeSpan? OutTime { get; set; }

        public decimal TotalHoursWorked
        {
            get
            {
                if (InTime.HasValue && OutTime.HasValue)
                {
                    return (decimal)(OutTime.Value - InTime.Value).TotalHours;
                }
                return 0;
            }
        }

        // Automatically fetch First Name, Middle Name, Last Name, and Full Name from Employee
        public string FirstName => Employee?.FirstName ?? string.Empty;

        public string MiddleName => Employee?.MiddleName ?? string.Empty;

        public string LastName => Employee?.LastName ?? string.Empty;

        public string FullName => $"{FirstName} {MiddleName} {LastName}";
    }
}
