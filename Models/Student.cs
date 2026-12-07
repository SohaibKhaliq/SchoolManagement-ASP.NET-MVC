using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Student Name")]
        public string Name { get; set; } 

        [Required]
        [EmailAddress]
        [DisplayName("Email Address")]
        public string Email { get; set; }

        [Required]
        [Range(15,32)]
        [DisplayName("Age")]
        public int Age { get; set; }

        [DisplayName("CNIC")]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$")]
        public int CNIC { get; set; } = 0;

        [DisplayName("Date of Birth")]
        [Required]
        public DateTime DOB { get; set; }
    }
}
