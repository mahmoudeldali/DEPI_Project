using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class PatientHospitalReview
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Patient))]
        public int PatientId { get; set; }
        [ForeignKey(nameof(Hospital))]
        public int HospitalId { get; set; }
        public int Rating { get; set; }
        public string Review { get; set; }
        public string ImagePath { get; set; }
        public DateTime ReviewingDate { get; set; }
        // Navigation Properties
        public Patient Patient { get; set; }
        public Hospital Hospital { get; set; }
    }
}
