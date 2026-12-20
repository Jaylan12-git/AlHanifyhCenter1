using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.CourseDto
{
    public class GetCourseDto
    {
        public int Id { get; }
        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Houres { get; set; }

        public int GroupTeacherId { get; set; }
        public GroupTeacher GroupTeacher { get; set; } = null!;
        public ICollection<Group> Group { get; set; } = new List<Group>();

    }
}
