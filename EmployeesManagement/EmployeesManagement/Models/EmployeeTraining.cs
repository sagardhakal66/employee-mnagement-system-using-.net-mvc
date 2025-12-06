namespace EmployeesManagement.Models
{
    public class EmployeeTraining
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int TrainingProgramId { get; set; }
        public TrainingProgram? TrainingProgram { get; set; }

        public bool IsCompleted { get; set; }

        public string? CertificatePath { get; set; }

    }

}
