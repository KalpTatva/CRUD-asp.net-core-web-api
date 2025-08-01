using System;
using System.Collections.Generic;

namespace webapi.Repository.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public string CourseContent { get; set; } = null!;

    public int Credits { get; set; }

    public string Department { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public string? CreatedAt { get; set; }

    public string? EditedAt { get; set; }

    public int? CreatedById { get; set; }

    public int? EditedById { get; set; }

    public int? DeletedById { get; set; }

    public string? DeletedAt { get; set; }

    public virtual ICollection<UserCourseMapping> UserCourseMappings { get; set; } = new List<UserCourseMapping>();
}
