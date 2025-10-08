using Microsoft.EntityFrameworkCore;
using WebAPI_CodeFirst_CRUD_Employ.Models;

namespace WebAPI_CodeFirst_CRUD_Employ.Models
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
    }
}
