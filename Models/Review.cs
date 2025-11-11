namespace ManoVecina.API.Models;

public class Review
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public int ClientId { get; set; }
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
}
