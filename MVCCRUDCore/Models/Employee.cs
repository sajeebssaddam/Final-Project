using System.ComponentModel.DataAnnotations;

namespace MVCCRUDCore.Models
{
    public class Employee
    {
        [Key]
        public int EmpId {  get; set; }
        [Required]
        public string? EmpName { get; set; }
        public string? Email { get; set; }
        public string? Department { get; set; }
    }
}
