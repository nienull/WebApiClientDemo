using System;
using System.Collections.Generic;

namespace WebApiClientDemo.Models;

public partial class Course
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int TeacherId { get; set; }

    public int MainCourseId { get; set; }

    public virtual ICollection<CourseStudent> CourseStudents { get; set; } = new List<CourseStudent>();

    public virtual MainCourse MainCourse { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
