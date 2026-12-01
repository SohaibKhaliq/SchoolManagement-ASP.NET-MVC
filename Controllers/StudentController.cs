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

    }
}
