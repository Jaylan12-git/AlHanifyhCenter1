using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Contracts.Application
{
   


    public interface ICourseService
    {
        Task<Course?> GetCourseByIdAsync(int id);
        Task<IReadOnlyList<Course>> GetAllAsync();

        Task<int> CreateCourseAsync( string name,string description,  string admin, int hours,int teacherId);

        Task UpdateCourseAsync( int courseId, string name,  string description, int hours,int TeacherId);

        Task AddGroupToCourseAsync( int courseId, int groupId);

        Task DeleteCourseAsync(int courseId);

        //عمليات خاصة بالمعلم
        Task<GroupTeacher?> GetTeacherByIdAsync(int id);
        Task<IReadOnlyList<GroupTeacher>> GetAllTeachersAsync();

        Task<int> CreateTecherAsync( string name,int age, string phoneNumber);

        Task UpdateTeacherInfoAsync(int teacherId, string name, int age,string phoneNumber);

        Task AssignGroupAsync(int teacherId, int groupId);

        Task DeleteAsync(int teacherId);
    }
}
