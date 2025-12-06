using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeesManagement.Models
{
    public class EmployeeBenefit
    {
        public int Id { get; set; }

        [Required]
        public string? BenefitType { get; set; } // e.g., Gym Membership, Healthcare, etc.

        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public bool IsActive => EndDate == null || EndDate > DateTime.Today;

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public string? WellnessActivity { get; set; } // Optional logging: e.g., "Completed fitness challenge"
    }
}
