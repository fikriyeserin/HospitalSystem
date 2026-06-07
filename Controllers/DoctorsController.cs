using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Controllers;

public class DoctorsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public DoctorsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? search, string? specialty)
    {
        var query = _context.Doctors.Include(d => d.Reviews).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d => d.FullName.Contains(search) || d.HospitalName.Contains(search) || d.Specialty.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(specialty))
        {
            query = query.Where(d => d.Specialty == specialty);
        }

        ViewBag.Specialties = await _context.Doctors.Select(d => d.Specialty).Distinct().OrderBy(s => s).ToListAsync();
        ViewBag.Search = search;
        ViewBag.Specialty = specialty;
        return View(await query.OrderBy(d => d.FullName).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.Reviews).ThenInclude(r => r.AppUser)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new Doctor { HospitalName = "CET Hospital", ImageUrl = "/images/doctors/default.svg" });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doctor doctor, IFormFile? photo)
    {
        doctor.HospitalName = "CET Hospital";
        doctor.ImageUrl = await SavePhotoAsync(photo, doctor.ImageUrl);

        if (!ModelState.IsValid) return View(doctor);

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        TempData["Message"] = "Doctor added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Doctor doctor, IFormFile? photo)
    {
        if (id != doctor.Id) return BadRequest();

        doctor.HospitalName = "CET Hospital";
        doctor.ImageUrl = await SavePhotoAsync(photo, doctor.ImageUrl);

        if (!ModelState.IsValid) return View(doctor);

        _context.Doctors.Update(doctor);
        await _context.SaveChangesAsync();
        TempData["Message"] = "Doctor updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.Appointments)
            .Include(d => d.Reviews)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.Appointments)
            .Include(d => d.Reviews)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return NotFound();

        if (doctor.Appointments.Any() || doctor.Reviews.Any())
        {
            ModelState.AddModelError(string.Empty, "This doctor has appointments or reviews, so the record cannot be deleted.");
            return View(doctor);
        }

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();
        TempData["Message"] = "Doctor deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SavePhotoAsync(IFormFile? photo, string? currentImageUrl)
    {
        if (photo == null || photo.Length == 0)
        {
            return string.IsNullOrWhiteSpace(currentImageUrl) ? "/images/doctors/default.svg" : currentImageUrl;
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
        {
            return string.IsNullOrWhiteSpace(currentImageUrl) ? "/images/doctors/default.svg" : currentImageUrl;
        }

        var folderPath = Path.Combine(_environment.WebRootPath, "images", "doctors");
        Directory.CreateDirectory(folderPath);

        var fileName = $"doctor_{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await photo.CopyToAsync(stream);

        return $"/images/doctors/{fileName}";
    }
}
