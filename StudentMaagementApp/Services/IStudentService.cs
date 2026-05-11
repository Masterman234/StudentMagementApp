using StudentMaagementApp.DTO_s;

namespace StudentMaagementApp.Services;

public interface IStudentService
{
    Task<BaseResponse<IEnumerable<StudentDto>>> GetAllStudentAsync(CancellationToken cancellationToken);
    Task<BaseResponse<StudentDto>> CreateAsync(CreateStudentDto request, CancellationToken cancellationToken);
    Task<BaseResponse<bool>> UpdateAsync(StudentDto request, CancellationToken cancellationToken);
    Task<BaseResponse<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken);

}
