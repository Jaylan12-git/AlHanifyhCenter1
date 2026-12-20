using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Session
    {
        public int Id{ get; }
        public DateTime SessionDate { get; set; }
        public bool Done { get; set; }

        public ICollection<Times> Times { get; set; } = new List<Times>();
        public ICollection<Days> Days { get; set; } = new List<Days>();
        public ICollection<StudentAttend> StudentAttends { get; set; } = new List<StudentAttend>();

    }
}
