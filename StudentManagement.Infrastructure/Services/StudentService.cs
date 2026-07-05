using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Models;
using StudentManagement.Infrastructure.Context;

namespace StudentManagement.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        // Get all students with their grades
        public List<Student> GetAll()
        {
            return _context.Students
                .Include(s => s.Grades)
                .ToList();
        }

        // Get one student by id
        public Student GetById(int id)
        {
            return _context.Students
                .Include(s => s.Grades)
                .FirstOrDefault(s => s.Id == id);
        }

        // Add new student
        public void Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public void Update(Student student)
        {
            var existing = _context.Students
        .FirstOrDefault(s => s.Id == student.Id);

            if (existing == null) return;

            existing.FullName = student.FullName;
            existing.StudentNumber = student.StudentNumber;
            existing.Department = student.Department;

            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.Id == id); // ← use id directly

            if (student == null) return;

            _context.Students.Remove(student);
            _context.SaveChanges();
        }

        // Filter by department
        public List<Student> GetStudentsByDepartment(
            string department)
        {
            return _context.Students
                .Include(s => s.Grades)
                .Where(s => s.Department == department)
                .ToList();
        }
        public List<Student> SearchByName(
            string name)
        {
            return _context.Students
                .Include(s => s.Grades)
                .Where(s => s.FullName
                .ToLower()
                .Contains(name.ToLower()))
                .ToList();
        }

        // Calculate average GPA
        public decimal CalculateGPA(int studentId)
        {
            var grades = _context.Grades
                .Where(g => g.StudentId == studentId)
                .ToList();

            if (!grades.Any()) return 0;

            return grades.Average(g => g.Score);
        }

        // Top 5 students in a department
        public List<Student> GetTop5ByDepartment(
            string department)
        {
            return _context.Students
                .Include(s => s.Grades)
                .Where(s => s.Department == department)
                .OrderByDescending(s =>
                    s.Grades.Any()
                    ? s.Grades.Average(g => g.Score)
                    : 0)
                .Take(5)
                .ToList();
        }
    }
}