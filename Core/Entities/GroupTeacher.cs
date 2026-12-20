using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class GroupTeacher
    {
        public int Id { get; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }

        public ICollection<Group> Groups { get; set; } = new List<Group>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();


    }
}
