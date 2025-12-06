using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class Asset
    {
        public int Id { get; set; }

        [Required]
        public string? AssetName { get; set; }

        public string? SerialNumber { get; set; }

        public string? AssetType { get; set; } // Laptop, Phone, ID Card, etc.

        public string? Status { get; set; } // Available, Assigned, Returned, Damaged

        public DateTime PurchaseDate { get; set; }

        public string? Description { get; set; }

        public ICollection<AssetAssignment>? Assignments { get; set; }
    }
}
