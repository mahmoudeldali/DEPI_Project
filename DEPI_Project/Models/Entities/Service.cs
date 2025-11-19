using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        // Foreign Key
        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        // Navigation Property
        public Doctor Doctor { get; set; }
    }
}
