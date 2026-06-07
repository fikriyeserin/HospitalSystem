using System.ComponentModel.DataAnnotations;

namespace HospitalAppointmentSystem.ViewModels;

public class AppointmentCreateViewModel
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select an appointment date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Appointment Date")]
    public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "Please select an appointment time.")]
    [Display(Name = "Appointment Time")]
    public string TimeSlot { get; set; } = "09:00";

    [StringLength(300)]
    public string? Note { get; set; }
}
