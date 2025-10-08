using System.ComponentModel.DataAnnotations;

namespace WebAPI_CodeFirst_CRUD_Employ.Models
{
    public class Employee
    {
        [Required]
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Range(10000,200000)]
        public decimal? Salary{  get; set; }
    }
}
