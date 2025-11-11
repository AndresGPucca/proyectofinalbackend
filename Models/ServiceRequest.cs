namespace ManoVecina.API.Models;

public enum RequestStatus { Pending, Accepted, Completed, Canceled }

public class ServiceRequest
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int WorkerId { get; set; }
    public int ServiceId { get; set; }
    public DateTime DateRequested { get; set; } = DateTime.UtcNow;
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
}
