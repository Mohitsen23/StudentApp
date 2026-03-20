using Microsoft.AspNetCore.Mvc;
using MVCPractice.Models;

namespace MVCPractice.Controllers
{
    // Student Controller 
    public class StudentController : Controller
    {
        public ApplicationDBContext _Context;
        public StudentController(ApplicationDBContext Context)
        {
            _Context = Context;
        }

        public IActionResult Index()
        {
            var students = _Context.students.ToList();
            return View(students);
        }

        public IActionResult Create()
        {
           return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            _Context.students.Add(student);
            _Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
