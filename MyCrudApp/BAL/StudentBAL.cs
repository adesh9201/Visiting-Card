using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyCrudApp.DAL;
using MyCrudApp.Models;

namespace MyCrudApp.BAL
{
    public class StudentBAL
    {
        private readonly StudentDAL _studentDAL;

        public StudentBAL(StudentDAL studentDAL)
        {
            _studentDAL = studentDAL;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _studentDAL.GetAllStudentsAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _studentDAL.GetStudentByIdAsync(id);
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name) || string.IsNullOrWhiteSpace(student.Email))
            {
                throw new ArgumentException("Name and Email are required.");
            }

            if (student.Age <= 0)
            {
                throw new ArgumentException("Age must be greater than zero.");
            }

            return await _studentDAL.AddStudentAsync(student);
        }

        public async Task<Student> UpdateStudentAsync(int id, Student student)
        {
            if (id != student.Id)
            {
                throw new ArgumentException("ID mismatch.");
            }

            if (!_studentDAL.StudentExists(id))
            {
                return null;
            }

            return await _studentDAL.UpdateStudentAsync(student);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _studentDAL.DeleteStudentAsync(id);
        }
    }
}
