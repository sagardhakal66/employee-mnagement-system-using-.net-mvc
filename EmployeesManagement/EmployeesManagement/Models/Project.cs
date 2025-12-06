using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public ICollection<ProjectTask>? ProjectTasks { get; set; }
    }

}
