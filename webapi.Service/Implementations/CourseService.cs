using webapi.Repository.Interfaces;
using webapi.Repository.Models;
using webapi.Service.Interfaces;

namespace webapi.Service.Implementations;

public class CourseService : ICourseService
{

    private ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public List<Course> GetAllCourses()
    {
        try
        {
            return _courseRepository.GetAllCourses();
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }
}
