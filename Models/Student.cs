using System.ComponentModel.DataAnnotations;

namespace MVCPractice.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }
        
        public string Email { get; set; }
    }
}
