using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class PatientDoctorReview
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Patient))]
        public int PatientId { get; set; }
        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        public int Rating { get; set; }
        public string Review { get; set; }
        public string ImagePath { get; set; }
        public DateTime ReviewingDate { get; set; }
        // Navigation Properties
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
    }
}
