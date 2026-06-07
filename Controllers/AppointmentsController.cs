using System.Security.Claims;
using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;
using HospitalAppointmentSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Controllers;

[Authorize]
public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AppointmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var appointments = await _context.Appointments
            .Include(a => a.Doctor)
            .Where(a => a.AppUserId == userId)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();
        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int doctorId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return NotFound();

        return View(new AppointmentCreateViewModel
        {
            DoctorId = doctor.Id,
            DoctorName = doctor.FullName,
            AppointmentDate = DateTime.Today.AddDays(1),
            TimeSlot = "09:00"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentCreateViewModel model)
    {
        var doctor = await _context.Doctors.FindAsync(model.DoctorId);
        if (doctor == null) return NotFound();
        model.DoctorName = doctor.FullName;

        if (!TimeSpan.TryParse(model.TimeSlot, out var selectedTime))
            ModelState.AddModelError(nameof(model.TimeSlot), "Please select a valid appointment time.");

        var selectedDateTime = model.AppointmentDate.Date.Add(selectedTime);

        if (selectedDateTime <= DateTime.Now)
            ModelState.AddModelError(nameof(model.AppointmentDate), "Appointment date and time must be in the future.");

        var exists = await _context.Appointments.AnyAsync(a =>
            a.DoctorId == model.DoctorId &&
            a.AppointmentDate == selectedDateTime &&
            a.Status != "Cancelled");

        if (exists)
            ModelState.AddModelError(string.Empty, "This appointment time is already booked. Please choose another time.");

        if (!ModelState.IsValid) return View(model);

        var appointment = new Appointment
        {
            DoctorId = model.DoctorId,
            AppUserId = GetUserId(),
            AppointmentDate = selectedDateTime,
            Note = model.Note
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        TempData["Message"] = "Appointment request created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetUserId();
        var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.AppUserId == userId);
        if (appointment == null) return NotFound();

        appointment.Status = "Cancelled";
        await _context.SaveChangesAsync();
        TempData["Message"] = "Appointment cancelled.";
        return RedirectToAction(nameof(Index));
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
