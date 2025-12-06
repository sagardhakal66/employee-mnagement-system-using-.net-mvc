using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class TrainingProgram
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<EmployeeTraining> EmployeeTrainings { get; set; } = new List<EmployeeTraining>(); // ✅ Initialized
    }

}
