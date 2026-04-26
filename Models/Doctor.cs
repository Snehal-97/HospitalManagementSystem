using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Contact must be exactly 10 digits.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Not a valid phone number")]
        public string Contact { get; set; }
    }
}
