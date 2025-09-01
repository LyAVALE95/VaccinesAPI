using System.ComponentModel.DataAnnotations;
using System.Reflection.PortableExecutable;

namespace VaccinesAPI.Models
{
    public class VaccineModule
    {
        [Required(ErrorMessage = "NO ID has provided")]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public List<Vaccine> Vaccines { get; set; } = new();

    }
}
