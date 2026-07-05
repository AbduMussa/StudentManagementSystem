using StudentManagement.Domain.Models;
using System.Collections.Generic;
using StudentManagement.Domain.Models;

namespace StudentManagement.Application.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetAll();
        Student GetById(int id);
        List<Student> SearchByName(string name);
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
        List<Student> GetStudentsByDepartment(string department);
        decimal CalculateGPA(int studentId);
        List<Student> GetTop5ByDepartment(string department);
    }
}
