using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Models;
using StudentManagement.UI.Helpers;

namespace StudentManagement.UI.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /Student/Index
        // GET: /Student/Index
        // GET: /Student/Index
        public IActionResult Index(int pageNumber = 1)
        {
            int pageSize = 5;
            var allStudents = _studentService.GetAll();
            var paginatedStudents = PaginatedList<Student>.Create(
                allStudents, pageNumber, pageSize);
            return View(paginatedStudents);
        }

        // GET: /Student/Details/1
        public IActionResult Details(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // GET: /Student/ByDepartment
        public IActionResult ByDepartment(string department)
        {
            var students = _studentService
                .GetStudentsByDepartment(department);
            return View("Index", students);
        }

        // GET: /Student/Top5
        public IActionResult Top5(string department)
        {
            var students = _studentService
                .GetTop5ByDepartment(department);
            return View("Index", students);
        }

        // ===== CREATE =====

        // GET: /Student/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Student/Create
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            _studentService.Add(student);
            return RedirectToAction("Index");
        }

        // ===== EDIT =====

        // GET: /Student/Edit/1
        public IActionResult Edit(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Student/Edit/1
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            _studentService.Update(student);
            return RedirectToAction("Index");
        }

        // ===== DELETE =====

        // GET: /Student/Delete/1
        public IActionResult Delete(int id)
        {
            var student = _studentService.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Student/Delete/1
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _studentService.Delete(id);
            return RedirectToAction("Index");
        }
        public IActionResult Search(string name, int pageNumber = 1)
        {
            if (string.IsNullOrWhiteSpace(name))
                return RedirectToAction("Index");

            int pageSize = 5;
            var allStudents = _studentService.SearchByName(name);
            var paginatedStudents = PaginatedList<Student>.Create(
                allStudents, pageNumber, pageSize);

            ViewBag.SearchTerm = name;
            return View(paginatedStudents);
        }
    }
}