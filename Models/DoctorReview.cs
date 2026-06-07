using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.Models;

public class DoctorReview
{
    public int Id { get; set; }

    [Required]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required]
    public int AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    [Required, Range(1, 5)]
    public int Rating { get; set; }

    [Required, StringLength(500, MinimumLength = 5)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
