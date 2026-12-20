using Application.Dtos.StudentDto;
using Application.Dtos.StudentDto;
using Core.Contracts.Application;
using Core.Contracts.Infrastructure;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Application.Services
{

    public class StudentService(IRepository<Student> _StudentRepository) : IStudentService
    {
        public async Task<int> CreateFromDtoAsync(CreateStudentDto dto)
        {
            return await CreateAsync(
                dto.Name,
                dto.Age,
                dto.Qualification,
                dto.PhoneNumber,
                dto.Address);
        }
        public async Task<int> CreateAsync(string name, int Age, Qualification qualification, string phoneNumber, string address)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ArgumentException("لا يمكن اضافة طالب بدون اضافة اسمه او رقمه");
            }
            else
            {
                var newStudent = new Student
                {
                    Name = name,
                    Qualification = qualification,
                    Age = Age,
                    PhoneNumber = phoneNumber,
                    Address = address

                };
                await _StudentRepository.AddAsync(newStudent);
                return newStudent.Id;
            }
        }



        public async Task DeleteAsync(int studentId)
        {

            if (studentId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(studentId), "معرف الطالب غير صحيح");
            }
          
                var getStudent =await _StudentRepository.GetByIdAsync(studentId);
                if (getStudent is null)
                {
                    throw new KeyNotFoundException("لم يتم العثور على هذا الطالب");
                }
                _StudentRepository.Delete(getStudent); 
        }

        public Task<IReadOnlyList<Student>> GetAllAsync()
        {
            return _StudentRepository.GetAllAsync();
        }

        public Task<Student?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Student>> GetByQualificationAsync(Qualification qualification)
        {
            throw new NotImplementedException();
        }

        public Task UpdateInfoAsync(int studentId, string name, int age, Qualification newQualification, string newPhoneNumber)
        {
            throw new NotImplementedException();
        }
        private GetStudentDto MapDto(Student student)
        {
            return new GetStudentDto()
            {
                Id = student.Id,
                Age = student.Age,
                Name = student.Name,
                PhoneNumber = student.PhoneNumber,
                Qualification = student.Qualification,
                GroupRegisterations = student.GroupRegisterations

            };
        }


        }
    }

