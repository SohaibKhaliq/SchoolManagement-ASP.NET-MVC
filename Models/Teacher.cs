using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [DisplayName("Teacher Name")]
        public string Name { get; set; } = "ali";

        [Required]
        [MaxLength(20)]
        [DisplayName("Subject")]
        public string Subject { get; set; }

        [DisplayName("Age")]
        public int Age { get; set; }



    }
}
