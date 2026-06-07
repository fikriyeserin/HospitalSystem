using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Specialty { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string HospitalName { get; set; } = string.Empty;

    [StringLength(700)]
    public string Biography { get; set; } = string.Empty;

    [StringLength(250)]
    public string? ImageUrl { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<DoctorReview> Reviews { get; set; } = new List<DoctorReview>();
}
