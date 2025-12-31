using System.ComponentModel.DataAnnotations;

namespace webDevelopment.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Class is required")]
        public int Clas { get; set; }
        [Required(ErrorMessage = "Number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter 10 digit number")]
        public string Number { get; set; }

        [Required(ErrorMessage = "DOB of birth is required")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Gender of birth is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "ourse of birth is required")]
        public string Course { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid email")]
        public string Email { get; set; }
    }

}
