using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;



namespace Core.Contracts.Application
{


   

    public interface IStudentService
    {
        // الاستعلامات
        Task<Student?> GetByIdAsync(int id);
        Task<IReadOnlyList<Student>> GetAllAsync();
        Task<IReadOnlyList<Student>> GetByQualificationAsync(Qualification qualification);

        // عمليات إدارة الطالب
        Task<int> CreateAsync(string Name,int Age, Qualification Qualification, string PhoneNumber, string Address);

        Task UpdateInfoAsync( int studentId, string name,int age, Qualification newQualification, string newPhoneNumber);

        Task DeleteAsync(int studentId);
    }
}
