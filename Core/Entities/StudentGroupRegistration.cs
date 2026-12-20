using Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class StudentGroupRegistration
    {
        public int Id { get; }
        public DateTime RegisterationDate { get; set; }
        public Money PayedAmount { get; set; }
        public Money RemainedAmount { get;  set; }



        public Student StudentId { get; set; }
        public Student Student { get; set; } = null;

        public Student GroupId { get; set; }
        public Student Group { get; set; } = null;

    }
}
