using EventTicketSystem.Models;

namespace EventTicketSystem.Persistence;

public class AppData
{
    public List<User> Users { get; set; } = new();
    public List<Event> Events { get; set; } = new();
    public List<Purchase> Purchases { get; set; } = new();

    public int NextUserId { get; set; } = 1;
    public int NextEventId { get; set; } = 1;
    public int NextPurchaseId { get; set; } = 1;

    public int NextTicketTypeId { get; set; } = 1;
}
