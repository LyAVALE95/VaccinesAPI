namespace VaccinesAPI.Models
{
    public class VaccineCompany
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public List<Vaccine> Vaccines { get; set; } = new();
    }
}
