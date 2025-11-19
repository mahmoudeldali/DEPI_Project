using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class Hospital
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Rank { get; set; }
        public decimal AverageCost { get; set; }
        public string HospitalPhone { get; set; }
        public string EmergencyPhone { get; set; }

        //navigation properties
        public List<Department> Departments { get; set; }
        public List<DoctorHospitalReview> DoctorHospitalReviews { get; set; }
        public Doctor Doctor { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
    }
}
