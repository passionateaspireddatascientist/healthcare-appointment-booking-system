using HealthcareAppointmentBooking.Web.Data;
using HealthcareAppointmentBooking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HealthcareAppointmentBooking.Web.Controllers;

public class DoctorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DoctorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Doctors.Include(d => d.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d => d.FullName.Contains(search) || d.Specialization.Contains(search));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(d => d.FullName).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadDepartments();
        return View(new Doctor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doctor doctor)
    {
        if (!ModelState.IsValid)
        {
            await LoadDepartments();
            return View(doctor);
        }

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor is null)
        {
            return NotFound();
        }

        await LoadDepartments();
        return View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Doctor doctor)
    {
        if (id != doctor.DoctorId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartments();
            return View(doctor);
        }

        _context.Update(doctor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor is null)
        {
            return NotFound();
        }

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartments()
    {
        ViewBag.Departments = new SelectList(await _context.Departments.OrderBy(d => d.DepartmentName).ToListAsync(), "DepartmentId", "DepartmentName");
    }
}
