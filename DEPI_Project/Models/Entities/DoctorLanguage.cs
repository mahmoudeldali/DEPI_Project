using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class DoctorLanguage
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        public string Language { get; set; }
        // Navigation Property
        public Doctor Doctor { get; set; }
    }
}
