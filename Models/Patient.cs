using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Range(1, 150, ErrorMessage = "Age must be a positive number and reasonable.")]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Contact must be exactly 10 digits.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Not a valid phone number")]
        public string Contact { get; set; }

        [StringLength(200)]
        public string Address { get; set; }
    }
}
