namespace VaccinesAPI.Models
{
    public class VaccineRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        public int VaccineId { get; set; }
        public Vaccine Vaccine { get; set; } = null!;
        public DateTime AdministrationDate { get; set; }
        public string AdministeredBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
