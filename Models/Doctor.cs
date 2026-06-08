using System.ComponentModel.DataAnnotations;

namespace HealthcareAppointmentBooking.Web.Models;

public class Doctor
{
    public int DoctorId { get; set; }

    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(30)]
    public string AvailabilityStatus { get; set; } = "Available";

    public Department? Department { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
