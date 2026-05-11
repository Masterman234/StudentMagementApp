using StudentMaagementApp.Models;

namespace StudentMaagementApp.Repositories;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Student> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Student student, CancellationToken cancellationToken = default);
    Task UpdateAsync(Student student, CancellationToken cancellationToken = default);
    Task DeleteAsync(Student student, CancellationToken cancellationToken = default);
    Task<bool> ExistAsyncByEmail(string email, CancellationToken cancellationToken = default);
}
