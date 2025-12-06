namespace EmployeesManagement.Models
{
    public class EmployeeDocument
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public string? DocumentName { get; set; }
        public string? FilePath { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.Now;
    }

}
