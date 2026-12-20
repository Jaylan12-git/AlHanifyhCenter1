using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.CourseDto
{
    public class CreateCourseDto
    {
        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Houres { get; set; }

        public int GroupTeacherId { get; set; }
        public GroupTeacher GroupTeacher { get; set; } = null!;
    }
}
