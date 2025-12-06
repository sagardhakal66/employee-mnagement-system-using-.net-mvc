namespace EmployeesManagement.Models
{
    public class PerformanceReview
    {
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int Id { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime ReviewDate { get; set; }
        public string? Comments { get; set; }
        public int Rating { get; set; } // Rating out of 5
    }

}
