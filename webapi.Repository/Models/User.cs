using System;
using System.Collections.Generic;

namespace webapi.Repository.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string UserEmail { get; set; } = null!;

    public int RoleId { get; set; }

    public string Password { get; set; } = null!;

    public virtual ICollection<UserCourseMapping> UserCourseMappings { get; set; } = new List<UserCourseMapping>();
}
