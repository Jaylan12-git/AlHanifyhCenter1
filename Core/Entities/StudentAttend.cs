using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class StudentAttend
    {
        public int Id { get; }
        public bool IsAttended { get; set; }

        public  int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public int SessionId { get; set; }  

        public Session Session { get; set; } = null!;
    }
}
