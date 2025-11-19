using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class HospitalAddress
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Hospital))]
        public int HospitalId { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Country { get; set; }
        public int ZipCode { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
