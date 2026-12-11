namespace EventTicketSystem.Models;

// Compozitie: Event contine o lista de TicketType
public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public DateTime Date { get; set; }
    public string Location { get; set; } = "";
    public string Description { get; set; } = "";
    public int Capacity { get; set; }
    
    public string Status { get; set; } = "Programat";

    public List<TicketType> TicketTypes { get; set; } = new();

    public bool IsPast => Date < DateTime.Now;

    public Event() { }

    public Event(int id, string title, string category, DateTime date, string location, string description, int capacity)
    {
        Id = id;
        Title = title;
        Category = category;
        Date = date;
        Location = location;
        Description = description;
        Capacity = capacity;
        Status = "Programat";
    }

    public int TotalSold()
    {
        int sum = 0;
        foreach (var t in TicketTypes)
            sum += t.Sold;
        return sum;
    }

    public int TotalAvailable()
    {
        int availableByEvent = Capacity - TotalSold();
        if (availableByEvent < 0) availableByEvent = 0;
        return availableByEvent;
    }

    public TicketType? GetTicketType(int ticketTypeId)
    {
        foreach (var t in TicketTypes)
            if (t.Id == ticketTypeId) return t;
        return null;
    }

    public override string ToString()
        => $"{Id}) {Title} | {Category} | {Date:yyyy-MM-dd HH:mm} | {Location} | Status: {Status} | Vandute: {TotalSold()} / {Capacity}";
}
