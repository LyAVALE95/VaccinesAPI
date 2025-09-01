using System.Numerics;

namespace VaccinesAPI.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string IdentificationNumber { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;
        public List<VaccineRecord> VaccineRecords { get; set; } = new();
    }
}
