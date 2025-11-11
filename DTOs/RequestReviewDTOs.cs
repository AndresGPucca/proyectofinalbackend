namespace ManoVecina.API.DTOs;

public class ServiceRequestCreateDto
{
    public int WorkerId { get; set; }
    public int ServiceId { get; set; }
    public DateTime? DateRequested { get; set; }
}

public class ServiceRequestUpdateStatusDto
{
    public string Status { get; set; } = "Pending";
}

public class ReviewCreateDto
{
    public int WorkerId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
