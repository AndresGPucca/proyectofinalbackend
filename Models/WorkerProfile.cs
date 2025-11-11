namespace ManoVecina.API.Models;

public class WorkerProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Trade { get; set; } = string.Empty; // e.g., Plumber
    public string Zone { get; set; } = string.Empty;  // district/area
    public string Bio { get; set; } = string.Empty;
    public string Availability { get; set; } = "Available"; // Available / Busy
    public double AverageRating { get; set; } = 0;
    public string? PhotoUrl { get; set; }
    public string? GalleryUrls { get; set; } // comma-separated
    public string? PhoneNumber { get; set; } // for WhatsApp

    public User? User { get; set; }
}
