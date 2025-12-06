using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeesManagement.Models
{
    public class EmpSalary
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal Allowances { get; set; }

        public decimal Deductions { get; set; }

        public decimal NetSalary => BasicSalary + Allowances - Deductions;

        public DateTime PaymentDate { get; set; }
    }
}
