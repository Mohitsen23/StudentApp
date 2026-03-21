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
                new Student { Id = 2, Name = "Pooja", Age = 24, Email = "ppoja@example.com" },
                new Student { Id = 3, Name = "Manish", Age = 21, Email = "manish@example.com" },
                new Student { Id = 4, Name = "Rahul", Age = 23, Email = "rahul@example.com" }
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
