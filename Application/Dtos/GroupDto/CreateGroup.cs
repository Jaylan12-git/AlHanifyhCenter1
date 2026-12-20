using Core.Entities;
using Core.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.GroupDto
{
    public class CreateGroup
    {
        public string Name { get; set; } = string.Empty;
        public Money Total { get; set; }
        public DateTime StartingDate { get; set; }
        public DateTime FinishingDate { get; set; }

        public int CoursetId { get; set; }
        public Course Course { get; set; } = null!;

        public int GroupTeacherId { get; set; }
        public GroupTeacher GroupTeacher { get; set; } = null!;
    }
}
