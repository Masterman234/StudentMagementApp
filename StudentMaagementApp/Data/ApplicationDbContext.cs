using Microsoft.EntityFrameworkCore;
using StudentMaagementApp.Models;

namespace StudentMaagementApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> dbContextOptions): base(dbContextOptions)
    {

    }
    public DbSet<Student> Students { get; set; }
}
