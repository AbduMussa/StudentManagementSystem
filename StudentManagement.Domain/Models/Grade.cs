using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Domain.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public decimal Score { get; set; }

        // This connects Grade back to Student
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}