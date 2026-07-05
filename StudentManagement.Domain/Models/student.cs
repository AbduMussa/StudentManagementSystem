using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentManagement.Domain.Models
{
    public class Student
    {
        public int Id { get; set; }
       
        public string FullName { get; set; }
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Max 100 Characters")]
        public string StudentNumber { get; set; }
        [Required(ErrorMessage = "Student Number is required")]
        [StringLength(20, ErrorMessage = "Max 20 Characters")]
        public string Department { get; set; }
        [Required(ErrorMessage = "department is required")]
        [StringLength(50, ErrorMessage = "Max 50 Characters")]

        // One student has many grades
        public List<Grade> Grades { get; set; }
                         = new List<Grade>();
    }
}
