using Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Group
    {
        public int Id { get; }
        public string Name { get;  set; }=string.Empty;
        public int StoudentsCount { get;  set; }
        public Money Total { get; set; }
        public DateTime StartingDate {  get; set; }
        public DateTime FinishingDate { get; set; }
        public bool Done { get; set; }

        public int CoursetId { get; set; }
        public Course Course { get; set; } = null!;

        public int GroupTeacherId { get; set; }
        public GroupTeacher GroupTeacher { get; set; } = null!;

        public ICollection<StudentGroupRegistration> GroupRegisterations { get; set; } = new List<StudentGroupRegistration>();


    }
}
