using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.ViewModels;

public class ReviewCreateViewModel
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;

    [Required, Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required, StringLength(500, MinimumLength = 5)]
    public string Comment { get; set; } = string.Empty;
}
