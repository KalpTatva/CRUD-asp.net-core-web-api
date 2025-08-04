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
            return _context.Courses.Where(c => c.IsDeleted == false).OrderByDescending(c => c.CourseId).ToList();
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while fatching courses : {e.Message} ");
        }
    }

    public Course? GetCourseById(int id)
    {
        try
        {
            return _context.Courses.FirstOrDefault(c => c.CourseId == id);
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while fatching course : {e.Message} ");
        }
    }

    public void AddCourse(Course course)
    {
        try
        {
            _context.Courses.Add(course);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while adding course : {e.Message}");
        }
    }
    public void EditCourse(Course course)
    {
        try
        {
            _context.Courses.Update(course);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            throw new Exception($"Error occured while adding course : {e.Message}");
        }
    }

}
