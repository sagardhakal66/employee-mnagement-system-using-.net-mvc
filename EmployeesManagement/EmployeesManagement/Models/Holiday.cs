using System;
using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Holiday
    {
        public int Id { get; set; }

        [Required]
        public string? HolidayName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public string? Region { get; set; }

        public string? Description { get; set; }
    }
}
