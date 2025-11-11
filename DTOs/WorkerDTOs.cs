namespace ManoVecina.API.DTOs;

public class WorkerProfileCreateDto
{
    public string Trade { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Availability { get; set; } = "Available";
    public string? PhotoUrl { get; set; }
    public string? GalleryUrls { get; set; }
    public string? PhoneNumber { get; set; }
}

public class WorkerProfileUpdateDto : WorkerProfileCreateDto {}
