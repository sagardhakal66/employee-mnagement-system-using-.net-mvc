using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class RewardPoints
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; } // Foreign key to the Employee model

        public virtual Employee? Employee { get; set; } // Navigation property to Employee

        public int Points { get; set; } // Points available for redemption

        public DateTime DateAssigned { get; set; } = DateTime.Now; // Date when points were awarded
    }
}
