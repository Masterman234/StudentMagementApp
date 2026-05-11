using Microsoft.EntityFrameworkCore;
using StudentMaagementApp.Data;
using StudentMaagementApp.Models;

namespace StudentMaagementApp.Repositories;

public class StudentRepository(ApplicationDbContext context) : IStudentRepository
{
    public async Task AddAsync(Student student, CancellationToken cancellationToken = default)
    {
        context.Students.Add(student);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Student student, CancellationToken cancellationToken = default)
    {
        context.Students.Remove(student);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistAsyncByEmail(string email, CancellationToken cancellationToken = default)
    {
       return await context.Students.AnyAsync(s => s.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default)
    {
       return await context.Students.OrderBy(s => s.LastName).ToListAsync(cancellationToken);
    }

    public async Task<Student> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
       return await context.Students.FirstOrDefaultAsync(s => s.Id ==id, cancellationToken);
    }

    public async Task UpdateAsync(Student student, CancellationToken cancellationToken = default)
    {
         context.Students.Update(student);
        await context.SaveChangesAsync(cancellationToken);
    }
}
