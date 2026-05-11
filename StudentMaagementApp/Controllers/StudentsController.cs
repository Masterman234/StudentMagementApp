using Microsoft.AspNetCore.Mvc;
using StudentMaagementApp.DTO_s;
using StudentMaagementApp.Services;

namespace StudentMaagementApp.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;
    public StudentsController(StudentService studentService)
    {
        _studentService = studentService;
    }
    public async IActionResult Index(CancellationToken cancellationToken)
    {
        var response = await _studentService.GetAllStudentAsync(cancellationToken);
        if(!response.Success)
        {
            ViewBag.Error = response.Message;
            return View(new List<StudentDto>());
        }
        return View(response.Data);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create()
    {
        return View();
    }
}
