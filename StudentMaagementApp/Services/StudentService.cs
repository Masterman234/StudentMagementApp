using Azure;
using StudentMaagementApp.Data;
using StudentMaagementApp.DTO_s;
using StudentMaagementApp.Models;
using StudentMaagementApp.Repositories;

namespace StudentMaagementApp.Services;

public class StudentService : IStudentService
{
    private readonly StudentRepository _repository;
    public StudentService(StudentRepository repository)
    {
        _repository = repository;
    }
    private StudentDto MapToDto(Student s) => new StudentDto
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        DateOfBirth = s.DateOfBirth,
        EnrollmentDate = s.EnrollmentDate,
        Gender = s.Gender
    };


    public async Task<BaseResponse<StudentDto>> CreateAsync(CreateStudentDto request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            return new BaseResponse<StudentDto>
            {
                Success = false,
                Message = "Student data cannot be null",
                Data = null
            };


        }

        var exist = await _repository.ExistAsyncByEmail(request.Email, cancellationToken);
        {
            if (exist)
            {
                return new BaseResponse<StudentDto>
                {
                    Success = false,
                    Message = "Student already exist",
                    Data = null

                };
            }

            var student = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth,
                EnrollmentDate = DateTime.Now,
                Gender = request.Gender,
            };

            await _repository.AddAsync(student, cancellationToken);
            return new BaseResponse<StudentDto>
            {
                Success = true,
                Message = "Student created successfully",
                Data = MapToDto(student)
            };

        }
    }

    public async Task<BaseResponse<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var student = await _repository.GetByIdAsync(id, cancellationToken);

        if (student == null)
        {
            return new BaseResponse<bool>
            {
                Success = false,
                Message = "Student Id not found",
                Data = false

            };
        }

        await _repository.DeleteAsync(student, cancellationToken);
        return new BaseResponse<bool>
        {
            Success = true,
            Message = "Student deleted successfully",
            Data = true

        };

    }

    public async Task<BaseResponse<IEnumerable<StudentDto>>> GetAllStudentAsync(CancellationToken cancellationToken)
    {
        var students = await _repository.GetAllAsync(cancellationToken);

        if (!students.Any())
        {
            return new BaseResponse<IEnumerable<StudentDto>>
            {
                Success = true,
                Message = "No students found",
                Data = new List<StudentDto>()
            };
        }
        var result = students.Select(s => new StudentDto
        {
            Id = s.Id,
            DateOfBirth = s.DateOfBirth,
            Email = s.Email,
            EnrollmentDate = s.EnrollmentDate,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Gender = s.Gender,

        }).ToList();

        return new BaseResponse<IEnumerable<StudentDto>>
        {
            Success = true,
            Message = "Students retrieved successfully",
            Data = result
        };

    }



    public async Task<BaseResponse<bool>> UpdateAsync(StudentDto request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            return new BaseResponse<bool>
            {
                Success = false,
                Message = "Request cannot be null",
                Data = false
            };
        }

        var student = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (student == null)
        {
            return new BaseResponse<bool>
            {
                Success = false,
                Message = "Student does not exist",
                Data = false
            };
        }
       
            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.Email = request.Email;
            student.DateOfBirth = request.DateOfBirth;
            student.Gender = request.Gender;
            student.EnrollmentDate = request.EnrollmentDate;


        await _repository.UpdateAsync(student, cancellationToken);
        return new BaseResponse<bool>
        {
            Success = true,
            Message = "Student updated successfully",
            Data = true
        };

    }
}
