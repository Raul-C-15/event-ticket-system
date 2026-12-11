namespace EventTicketSystem.Models;

public class Purchase
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int EventId { get; set; }
    public int TicketTypeId { get; set; }
    public int Quantity { get; set; }
    public DateTime PurchasedAt { get; set; }
    
    public string Status { get; set; } = "Activ";

    public DateTime? CancelledAt { get; set; }

    public Purchase() { }

    public Purchase(int id, int clientId, int eventId, int ticketTypeId, int quantity)
    {
        Id = id;
        ClientId = clientId;
        EventId = eventId;
        TicketTypeId = ticketTypeId;
        Quantity = quantity;
        PurchasedAt = DateTime.Now;
        Status = "Activ";
    }

    public void Cancel()
    {
        Status = "Anulat";
        CancelledAt = DateTime.Now;
    }

    public override string ToString()
        => $"Achizitie #{Id} | EventId={EventId} | TicketTypeId={TicketTypeId} | Cantitate={Quantity} | {PurchasedAt:yyyy-MM-dd HH:mm} | Status={Status}";
}
