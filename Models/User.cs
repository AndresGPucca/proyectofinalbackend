namespace ManoVecina.API.Models;

public enum UserRole { Admin, Worker, Client }

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Client;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public WorkerProfile? WorkerProfile { get; set; }
}
