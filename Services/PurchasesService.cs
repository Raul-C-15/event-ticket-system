using EventTicketSystem.Models;
using EventTicketSystem.Persistence;
using EventTicketSystem.Utils;

namespace EventTicketSystem.Services;

public class PurchasesService
{
    private readonly AppData _data;
    private readonly JsonDatabase _db;
    private readonly EventsService _events;

    public PurchasesService(AppData data, JsonDatabase db, EventsService eventsService)
    {
        _data = data;
        _db = db;
        _events = eventsService;
    }

    public void BuyTickets(User client)
    {
        if (client.Role != "Client")
        {
            Console.WriteLine("Doar clientii pot cumpara bilete.");
            return;
        }

        Console.WriteLine("=== Cumparare bilete ===");
        _events.PrintAllEvents();

        var eventId = InputHelper.ReadInt("ID eveniment: ", min: 1);
        var ev = _events.GetById(eventId);

        if (ev == null)
        {
            Console.WriteLine("Eveniment inexistent.");
            return;
        }

        if (ev.Status == "Anulat")
        {
            Console.WriteLine("Evenimentul este ANULAT. Nu se pot cumpara bilete.");
            return;
        }

        Console.WriteLine("Detalii eveniment:");
        Console.WriteLine(ev);
        _events.PrintTicketTypes(ev);

        if (ev.TicketTypes.Count == 0)
        {
            Console.WriteLine("Nu exista tipuri de bilete pentru acest eveniment.");
            return;
        }

        var ticketTypeId = InputHelper.ReadInt("ID tip bilet: ", min: 1);
        var tt = ev.GetTicketType(ticketTypeId);

        if (tt == null)
        {
            Console.WriteLine("Tip bilet inexistent.");
            return;
        }

        var qty = InputHelper.ReadInt("Cantitate: ", min: 1);

        if (!tt.CanSell(qty))
        {
            Console.WriteLine("Nu sunt suficiente bilete disponibile pentru acest tip.");
            return;
        }

        if (ev.TotalSold() + qty > ev.Capacity)
        {
            Console.WriteLine("Depasesti capacitatea totala a evenimentului.");
            return;
        }

        tt.Sell(qty);

        var purchase = new Purchase(_data.NextPurchaseId++, client.Id, ev.Id, tt.Id, qty);
        _data.Purchases.Add(purchase);

        _db.Save(_data);

        Console.WriteLine($"Cumparare reusita! Total: {qty} x {tt.Price} = {qty * tt.Price}");
        Console.WriteLine("ID achizitie: " + purchase.Id);
    }

    public void PrintMyTickets(User client, bool onlyActive)
    {
        if (client.Role != "Client")
        {
            Console.WriteLine("Doar clientii au bilete.");
            return;
        }

        Console.WriteLine(onlyActive ? "=== Biletele mele (active) ===" : "=== Istoric achizitii ===");

        var list = new List<Purchase>();

        foreach (var p in _data.Purchases)
        {
            if (p.ClientId != client.Id)
                continue;

            var ev = _events.GetById(p.EventId);

            if (onlyActive)
            {
                if (p.Status == "Activ" && ev != null && !ev.IsPast)
                    list.Add(p);
            }
            else
            {
                if (p.Status == "Anulat" || (ev != null && ev.IsPast))
                    list.Add(p);
            }
        }

        if (list.Count == 0)
        {
            Console.WriteLine("(nimic de afisat)");
            return;
        }

        foreach (var p in list)
        {
            var ev = _events.GetById(p.EventId);
            var ticketName = "(tip necunoscut)";

            if (ev != null)
            {
                var tt = ev.GetTicketType(p.TicketTypeId);
                if (tt != null) ticketName = tt.Name;
            }

            Console.WriteLine($"#{p.Id} | {ev?.Title ?? "Eveniment sters"} | {ticketName} | qty={p.Quantity} | {p.PurchasedAt:yyyy-MM-dd HH:mm} | {p.Status}");
        }
    }

    public void CancelTicket(User client)
    {
        if (client.Role != "Client")
        {
            Console.WriteLine("Doar clientii pot anula bilete.");
            return;
        }

        Console.WriteLine("=== Anulare bilet ===");
        PrintMyTickets(client, onlyActive: true);

        var purchaseId = InputHelper.ReadInt("ID achizitie de anulat: ", min: 1);

        Purchase? purchase = null;
        foreach (var p in _data.Purchases)
        {
            if (p.Id == purchaseId && p.ClientId == client.Id)
            {
                purchase = p;
                break;
            }
        }

        if (purchase == null)
        {
            Console.WriteLine("Achizitie inexistenta.");
            return;
        }

        if (purchase.Status == "Anulat")
        {
            Console.WriteLine("Achizitia este deja anulata.");
            return;
        }

        var ev = _events.GetById(purchase.EventId);
        if (ev == null)
        {
            Console.WriteLine("Evenimentul a fost sters. Nu mai poti anula aici.");
            return;
        }

        // regula simpla:
        // - daca evenimentul e anulat, poti anula oricand
        // - altfel, poti anula doar daca mai sunt >24h pana la eveniment
        if (ev.Status != "Anulat")
        {
            var hoursLeft = (ev.Date - DateTime.Now).TotalHours;

            if (hoursLeft < 24)
            {
                Console.WriteLine("Nu poti anula daca sunt mai putin de 24h pana la eveniment.");
                return;
            }
        }

        var tt = ev.GetTicketType(purchase.TicketTypeId);
        if (tt != null)
            tt.CancelSold(purchase.Quantity);

        purchase.Cancel();
        _db.Save(_data);

        Console.WriteLine("Anulare reusita.");
    }
}
