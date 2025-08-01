using webapi.Repository.Models;

namespace webapi.Repository.Interfaces;

public interface ICourseRepository
{
    List<Course> GetAllCourses();
}
