using HealthcareAppointmentBooking.Web.Data;
using HealthcareAppointmentBooking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HealthcareAppointmentBooking.Web.Controllers;

public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AppointmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(DateTime? appointmentDate)
    {
        var query = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ThenInclude(d => d.Department)
            .AsQueryable();

        if (appointmentDate.HasValue)
        {
            query = query.Where(a => a.AppointmentDate.Date == appointmentDate.Value.Date);
        }

        ViewBag.AppointmentDate = appointmentDate?.ToString("yyyy-MM-dd");
        return View(await query.OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadDropdowns();
        return View(new Appointment { AppointmentDate = DateTime.Today, AppointmentTime = new TimeSpan(10, 0, 0) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        var duplicate = await _context.Appointments.AnyAsync(a =>
            a.DoctorId == appointment.DoctorId &&
            a.AppointmentDate.Date == appointment.AppointmentDate.Date &&
            a.AppointmentTime == appointment.AppointmentTime &&
            a.Status == "Booked");

        if (duplicate)
        {
            ModelState.AddModelError(string.Empty, "Doctor already has an appointment at the selected date and time.");
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(appointment);
        }

        appointment.Status = "Booked";
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        await LoadDropdowns();
        return View(appointment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Appointment appointment)
    {
        if (id != appointment.AppointmentId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(appointment);
        }

        _context.Update(appointment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ThenInclude(d => d.Department)
            .FirstOrDefaultAsync(a => a.AppointmentId == id);

        return appointment is null ? NotFound() : View(appointment);
    }

    public async Task<IActionResult> Cancel(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return NotFound();
        }

        appointment.Status = "Cancelled";
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdowns()
    {
        ViewBag.Patients = new SelectList(await _context.Patients.OrderBy(p => p.FullName).ToListAsync(), "PatientId", "FullName");
        ViewBag.Doctors = new SelectList(await _context.Doctors.OrderBy(d => d.FullName).ToListAsync(), "DoctorId", "FullName");
    }
}
