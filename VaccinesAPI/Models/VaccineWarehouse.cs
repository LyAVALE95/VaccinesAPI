namespace VaccinesAPI.Models
{
    public class VaccineWarehouse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Capacity { get; set; }
        public decimal CurrentStock { get; set; }
        public List<Vaccine> Vaccines { get; set; } = new();
    }
}
