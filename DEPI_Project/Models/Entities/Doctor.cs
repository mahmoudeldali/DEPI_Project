using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class Doctor
    {
        public int id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
        public bool Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string MaritalStatus { get; set; }
        public string Specialization { get; set; }
        public string SubSpecialization { get; set; }
        public string Rank { get; set; }
        public string LicenseNumber { get; set; }
        public int YearsOfExperience { get; set; }
        public string NationalID { get; set; }
        //Navigation Properties
        [ForeignKey(nameof(HospitalAddress))]
        public string HospitalAddressId { get; set; }
        public HospitalAddress Address { get; set; }
        public List<Patient> Patients { get; set; }
        public List<Schedule> Schedules { get; set; }
        public List<Service> Services { get; set; }
        public List<DoctorHospitalReview> DoctorHospitalReviews { get; set; }
    }
}
