namespace EmployeesManagement.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public string? EmployeeName { get; set; }
        public string? Criteria { get; set; } // E.g., "Communication", "Teamwork"
        public int Score { get; set; } // Rating score
    }

}
