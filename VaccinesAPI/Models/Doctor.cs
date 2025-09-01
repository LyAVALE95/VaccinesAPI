using System.ComponentModel.DataAnnotations;

namespace VaccinesAPI.Models
{
    public class Doctor
    {
        [Required]
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public List<Patient> Patients { get; set; } = new();
    }
}
