using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Core.Entities;
using Core.ValueObjects;

namespace Core.Contracts.Application;

public interface IGroupService
{
    // الاستعلامات
    Task<Group?> GetByIdAsync(int id);
    Task<IReadOnlyList<Group>> GetAllAsync(ICollection<StudentGroupRegistration> GroupRegisterations);
    Task<IReadOnlyList<Group>> GetByCourseIdAsync(int courseId);
    Task<IReadOnlyList<Group>> GetByTeacherIdAsync(int groupTeacherId);

    // عمليات إدارة المجموعة
    Task<bool> CreateGroupAsync(string name, int courseId, int groupTeacherId, Money total, DateTime startingDate, DateTime finishingDate, bool Done);
    

    Task UpdateGroupAsync(int groupId, string name, DateTime startingDate,DateTime finishingDate, Money total);

    Task MarkAsDoneAsync(int groupId);

    Task DeleteGroupAsync(int groupId);

    //عمليات تسجيل طالب على كروب

    Task<ICollection<StudentGroupRegistration>> RegistratAsync(int groupId,int studentId, Money PayedAmount, Money RemainedAmount);
    Task UpdateRegistraionAsync(int groupId, DateTime RegisterationDate, Money PayedAmount, Money RemainedAmount, Student StudentId);
    Task PayRegistraionAsync(int groupId, Money PayedAmount, Student StudentI);
    Task DeleteRegistrationAsync(int StudentGroupRegistrationId);

}
