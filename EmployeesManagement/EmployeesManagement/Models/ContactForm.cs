namespace EmployeesManagement.Models
{
    public class ContactForm
    {
        public int Id { get; set; } // Primary Key
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.Now; // Optional: Timestamp
    }


}
