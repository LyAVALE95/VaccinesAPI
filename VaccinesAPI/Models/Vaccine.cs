namespace VaccinesAPI.Models
{
    public class Vaccine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime ExpirationDate { get; set; }
        public DateTime ManufactureDate { get; set; }
        public decimal Temperature { get; set; }
        public int Quantity { get; set; }
        public int VaccineModuleId { get; set; }
        public VaccineModule VaccineModule { get; set; } = null!;
        public int VaccineWarehouseId { get; set; }
        public VaccineWarehouse VaccineWarehouse { get; set; } = null!;
        public int VaccineCompanyId { get; set; }
        public VaccineCompany VaccineCompany { get; set; } = null!;
        public List<VaccineRecord> VaccineRecords { get; set; } = new();
    }
}
