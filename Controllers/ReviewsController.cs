using System.Security.Claims;
using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;
using HospitalAppointmentSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReviewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int doctorId)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null) return NotFound();

        return View(new ReviewCreateViewModel { DoctorId = doctor.Id, DoctorName = doctor.FullName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewCreateViewModel model)
    {
        var doctor = await _context.Doctors.FindAsync(model.DoctorId);
        if (doctor == null) return NotFound();
        model.DoctorName = doctor.FullName;

        if (!ModelState.IsValid) return View(model);

        var review = new DoctorReview
        {
            DoctorId = model.DoctorId,
            AppUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            Rating = model.Rating,
            Comment = model.Comment
        };

        _context.DoctorReviews.Add(review);
        await _context.SaveChangesAsync();
        TempData["Message"] = "Review added successfully.";
        return RedirectToAction("Details", "Doctors", new { id = model.DoctorId });
    }
}
