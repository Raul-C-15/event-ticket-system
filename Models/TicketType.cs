namespace EventTicketSystem.Models;

public class TicketType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public int Sold { get; set; }

    public int Available => Capacity - Sold;

    public TicketType() { }

    public TicketType(int id, string name, decimal price, int capacity)
    {
        Id = id;
        Name = name;
        Price = price;
        Capacity = capacity;
        Sold = 0;
    }

    public bool CanSell(int qty) => qty > 0 && qty <= Available;

    public void Sell(int qty)
    {
        if (!CanSell(qty))
            throw new InvalidOperationException("Nu sunt suficiente bilete disponibile pentru acest tip.");
        Sold += qty;
    }

    public void CancelSold(int qty)
    {
        if (qty <= 0)
            return;

        Sold -= qty;
        if (Sold < 0) Sold = 0;
    }

    public override string ToString()
        => $"{Id}) {Name} | Pret: {Price} | Capacitate: {Capacity} | Vandute: {Sold} | Disponibile: {Available}";
}
