using Microsoft.AspNetCore.Mvc;
using StudentDepartmentApp.Models;
namespace StudentDepartmentApp.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "Ahmed", Age = 20 },
    new Student { Id = 2, Name = "Sara", Age = 21 },
    new Student { Id = 3, Name = "Ali", Age = 22 }
};

            return View(students);

           
        }
    }
}
