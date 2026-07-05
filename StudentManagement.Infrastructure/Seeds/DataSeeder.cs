using StudentManagement.Domain.Models;
using StudentManagement.Infrastructure.Context;

namespace StudentManagement.Infrastructure.Seeds
{
    public class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Students.Any()) return;

            var students = new List<Student>
            {
                new Student
                {
                    FullName = "Ahmed Yilmaz",
                    StudentNumber = "2021001",
                    Department = "Computer Science",
                    Grades = new List<Grade>
                    {
                        new Grade { CourseName = "Math", Score = 85 },
                        new Grade { CourseName = "Physics", Score = 90 },
                        new Grade { CourseName = "History", Score = 78 }
                    }
                },
                new Student
                {
                    FullName = "Sara Kaya",
                    StudentNumber = "2021002",
                    Department = "Computer Science",
                    Grades = new List<Grade>
                    {
                        new Grade { CourseName = "Math", Score = 92 },
                        new Grade { CourseName = "Physics", Score = 88 },
                        new Grade { CourseName = "History", Score = 95 }
                    }
                },
                new Student
                {
                    FullName = "Mehmet Demir",
                    StudentNumber = "2021003",
                    Department = "Mathematics",
                    Grades = new List<Grade>
                    {
                        new Grade { CourseName = "Math", Score = 97 },
                        new Grade { CourseName = "Physics", Score = 82 },
                        new Grade { CourseName = "History", Score = 79 }
                    }
                },new Student
{
    FullName = "Ali Hassan",
    StudentNumber = "2021004",
    Department = "Computer Science",
    Grades = new List<Grade>
    {
        new Grade { CourseName = "Math", Score = 88 },
        new Grade { CourseName = "Physics", Score = 76 }
    }
},
new Student
{
    FullName = "Fatma Yildiz",
    StudentNumber = "2021005",
    Department = "Mathematics",
    Grades = new List<Grade>
    {
        new Grade { CourseName = "Math", Score = 95 },
        new Grade { CourseName = "Physics", Score = 91 }
    }
},
new Student
{
    FullName = "Omar Sahin",
    StudentNumber = "2021006",
    Department = "Computer Science",
    Grades = new List<Grade>
    {
        new Grade { CourseName = "Math", Score = 72 },
        new Grade { CourseName = "Physics", Score = 68 }
    }
},
new Student
{
    FullName = "Zeynep Koc",
    StudentNumber = "2021007",
    Department = "Physics",
    Grades = new List<Grade>
    {
        new Grade { CourseName = "Math", Score = 89 },
        new Grade { CourseName = "Physics", Score = 94 }
    }
}

            };

            context.Students.AddRange(students);
            context.SaveChanges();
        }
    }
}