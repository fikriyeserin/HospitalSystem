using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required]
    public int AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime AppointmentDate { get; set; }

    [StringLength(300)]
    public string? Note { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
