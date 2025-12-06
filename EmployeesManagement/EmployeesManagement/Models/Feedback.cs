namespace EmployeesManagement.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string? ReviewerName { get; set; }
        public string? EmployeeName { get; set; }
        public string? Comments { get; set; }
        public DateTime FeedbackDate { get; set; }
    }

}
