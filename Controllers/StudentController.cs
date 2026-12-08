using SchoolManagement.Data;
using SchoolManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;


namespace SchoolManagement.Controllers
{
    public class StudentController : Controller
    {
        private readonly Database _db;

        public StudentController(Database db)
        {
            this._db = db;
        }

        // READ Operation to get all students
        // GET: /Student/
        public IActionResult Index()
        {
            var students = _db.Students.ToList();
            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Store(Student student)
        {
            var s1 = new Student();
            s1.Name = student.Name;
            s1.Email = student.Email;
            s1.Age = student.Age;
            s1.DOB = student.DOB;
            s1.CNIC = student.CNIC;

            _db.Students.Add(s1);
            _db.SaveChanges();

            return RedirectToAction("Index");

        }

        public IActionResult Edit(int id)
        {
           
            var student = _db.Students.FirstOrDefault(s=>s.Id == id);
            return View(student);
        }

        public IActionResult Update(Student student)
        {
            // Update the student in the database
            var s1 = _db.Students.FirstOrDefault(s => s.Id == student.Id);
            if (s1 != null)
            {
                s1.Name = student.Name;
                s1.Email = student.Email;
                s1.Age = student.Age;
                s1.DOB = student.DOB;
                s1.CNIC = student.CNIC;
                _db.Students.Update(s1);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
