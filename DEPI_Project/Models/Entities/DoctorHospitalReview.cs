using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class DoctorHospitalReview
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        [ForeignKey(nameof(Hospital))]
        public int HospitalId { get; set; }
        public int Rating { get; set; }
        public string Review { get; set; }
        public string ImagePath { get; set; }
        public DateTime ReviewingDate { get; set; }
        // Navigation Properties
        public Doctor Doctor { get; set; }
        public Hospital Hospital { get; set; }
    }
}
