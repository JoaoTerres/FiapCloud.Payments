namespace FiapCloud.Payments.App.Dtos.Events;

public class UserCreatedEvent
{
    public Guid UserId { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public DateTime CreatedAt { get; set; }
}
