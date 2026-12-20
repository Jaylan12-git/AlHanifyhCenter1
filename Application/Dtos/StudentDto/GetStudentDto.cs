using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.StudentDto
{
    public class GetStudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public Qualification Qualification { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; }

        public ICollection<StudentGroupRegistration> GroupRegisterations { get; set; } = new List<StudentGroupRegistration>();
    }
}
