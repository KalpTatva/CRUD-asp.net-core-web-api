using webapi.Repository.Models;

namespace webapi.Service.Interfaces;

public interface ICourseService
{
    List<Course> GetAllCourses();
}
