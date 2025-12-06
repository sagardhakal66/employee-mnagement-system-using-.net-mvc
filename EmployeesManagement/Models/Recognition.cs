using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class Recognition
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; } // Foreign key to the Employee model

        public virtual Employee? Employee { get; set; } // Navigation property to Employee

        [Required]
        public string? NominationType { get; set; } // E.g., "Employee of the Month"

        public DateTime NominationDate { get; set; } = DateTime.Now;

        public int RewardPoints { get; set; } // Points awarded for the recognition

        [MaxLength(500)]
        public string? Reason { get; set; } // Reason for nomination

        public bool IsActive { get; set; } = true; // To mark active recognitions
    }
}
