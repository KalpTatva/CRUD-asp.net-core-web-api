using System.Linq;
using webapi.Repository.Interfaces;
using webapi.Repository.Models;

namespace webapi.Repository.Implementations;

public class CourseRepository : ICourseRepository
{
    private readonly SurpriseTaskContext _context;

    public CourseRepository(SurpriseTaskContext context)
    {
        _context = context;
    }


    public List<Course> GetAllCourses()
    {
        try
        {
            return _context.Courses.OrderByDescending(c => c.CourseId).ToList();
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while fatching courses : {e.Message} ");
        }
    }
}
