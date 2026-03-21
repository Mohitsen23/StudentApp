using Microsoft.AspNetCore.Mvc;
using MVCPractice.Models;

namespace MVCPractice.Controllers
{
    // Student Controller 
    public class StudentController : Controller
    {
       // public ApplicationDBContext _Context;
       // public StudentController(ApplicationDBContext Context)
       // {
        //    _Context = Context;
       // }

        public IActionResult Index()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Mohit", Age = 22, Email = "mohit@example.com" },
                new Student { Id = 2, Name = "Rahul", Age = 24, Email = "rahul@example.com" },
                new Student { Id = 3, Name = "Sneha", Age = 21, Email = "sneha@example.com" },
                new Student { Id = 4, Name = "Priya", Age = 23, Email = "priya@example.com" }
            };

            return View(students); 
        }

        public IActionResult Create()
        {
           return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
           // _Context.students.Add(student);
           // _Context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
