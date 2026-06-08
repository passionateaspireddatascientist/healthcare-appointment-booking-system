using System.ComponentModel.DataAnnotations;

namespace HealthcareAppointmentBooking.Web.Models;

public class Appointment
{
    public int AppointmentId { get; set; }

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [DataType(DataType.Time)]
    public TimeSpan AppointmentTime { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Booked";

    [MaxLength(250)]
    public string? ReasonForVisit { get; set; }

    public Patient? Patient { get; set; }

    public Doctor? Doctor { get; set; }
}
