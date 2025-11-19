using System.ComponentModel.DataAnnotations.Schema;

namespace DEPI_Project.Models.Entities
{
    public class DoctorSchedule
    {
        public int Id { get; set; }
        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        [ForeignKey(nameof(Schedule))]
        public int ScheduleId { get; set; }
        // Navigation Property
        public Doctor Doctor { get; set; }
        public Schedule Schedule { get; set; }
    }
}
