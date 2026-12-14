using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace StaffAccessApi.Controllers;

[ApiController]
[Route("api/company")]
public class CompanyController : ControllerBase
{
    [HttpGet("info")]
    public IActionResult GetInfo() => Ok("StaffAccess — компания по разработке ПО");

    // TODO: защитите этот метод атрибутом Authorize.
    [HttpGet("employees")]
    [Authorize]
    public IActionResult GetEmployees() => Ok(new List<Employee>
    {
        new() { Id = 1, FullName = "Иванов Алексей", Department = "ИТ", Position = "Программист" },
        new() { Id = 2, FullName = "Петрова Анна", Department = "Продажи", Position = "Менеджер" },
        new() { Id = 3, FullName = "Смирнов Павел", Department = "ИТ", Position = "Администратор" },
        new() { Id = 4, FullName = "Орлова Мария", Department = "Финансы", Position = "Бухгалтер" },
        new() { Id = 5, FullName = "Волков Дмитрий", Department = "Кадры", Position = "Специалист" }
    });


}
