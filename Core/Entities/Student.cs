using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public int Age { get; set; }
        public Qualification Qualification { get;  set; }
        public string PhoneNumber { get;  set; }= string.Empty;
        public string Address { get; set; }

        public ICollection<StudentGroupRegistration> 
            GroupRegisterations { get; set; } = new List<StudentGroupRegistration>();
        public ICollection<StudentAttend> StudentAttends { get; set; } = new List<StudentAttend>();
    }


        public enum Qualification
         {
        Elementary = 1, //ابتدائي
        Preparatory = 2,//اعدادي
        Secondary= 3,
        Inistitute=4,
        University = 5


    }
    
}
