using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        public string? Status { get; set; } // Pending, In Progress, Completed

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public string? AssignedToId { get; set; } // FK to ApplicationUser
        public ApplicationUser? AssignedTo { get; set; }
    }

}
