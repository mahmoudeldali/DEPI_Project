using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //navigation properties
        [ForeignKey(nameof(Hospital))]
        public int HospitalId { get; set; }
        
    }
}
