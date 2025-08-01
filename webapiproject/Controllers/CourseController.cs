using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using webapi.Repository.Models;
using webapi.Service.Interfaces;

namespace webapiproject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ICourseService _courseService;
    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [Route("[action]")]
    [HttpGet]
    public IActionResult GetCourses()
    {
        try
        {
            List<Course> courses = _courseService.GetAllCourses();
            if (courses.Any())
            {
                return Ok(new { message = "courses found successfully!", data = courses });
            }
            return NotFound(new { message = "No courses found!" });
        }
        catch (Exception e)
        {
            return StatusCode(500, $"{e.Message}");
        }
    }
}
