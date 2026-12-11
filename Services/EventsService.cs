using EventTicketSystem.Models;
using EventTicketSystem.Persistence;
using EventTicketSystem.Utils;

namespace EventTicketSystem.Services;

public class EventsService
{
    private readonly AppData _data;
    private readonly JsonDatabase _db;

    public EventsService(AppData data, JsonDatabase db)
    {
        _data = data;
        _db = db;
    }

    public List<Event> GetAll() => _data.Events;

    public Event? GetById(int id)
    {
        foreach (var e in _data.Events)
            if (e.Id == id) return e;
        return null;
    }

    public void PrintAllEvents()
    {
        Console.WriteLine("=== Evenimente ===");
        if (_data.Events.Count == 0)
        {
            Console.WriteLine("(nu exista evenimente)");
            return;
        }

        foreach (var e in _data.Events)
            Console.WriteLine(e);
    }

    public void CreateEvent()
    {
        Console.WriteLine("=== Creare eveniment ===");

        var title = InputHelper.ReadString("Titlu: ");
        var category = InputHelper.ReadString("Categorie: ");
        var date = InputHelper.ReadDateTime("Data (ex: 2026-02-10 18:00): ");
        var location = InputHelper.ReadString("Locatie: ");
        var description = InputHelper.ReadString("Descriere: ");
        var capacity = InputHelper.ReadInt("Capacitate: ", min: 1);

        var ev = new Event(_data.NextEventId++, title, category, date, location, description, capacity);
        _data.Events.Add(ev);

        _db.Save(_data);
    }

    public void UpdateEventDetails()
    {
        PrintAllEvents();
        var id = InputHelper.ReadInt("ID eveniment de modificat: ", min: 1);

        var ev = GetById(id);
        if (ev == null)
        {
            Console.WriteLine("Nu exista eveniment cu acest ID.");
            return;
        }

        Console.WriteLine("Lasa gol ca sa pastrezi valoarea veche.");

        var title = InputHelper.ReadOptionalString($"Titlu ({ev.Title}): ");
        var category = InputHelper.ReadOptionalString($"Categorie ({ev.Category}): ");
        var date = InputHelper.ReadOptionalDateTime($"Data ({ev.Date:yyyy-MM-dd HH:mm}): ");
        var location = InputHelper.ReadOptionalString($"Locatie ({ev.Location}): ");
        var description = InputHelper.ReadOptionalString($"Descriere ({ev.Description}): ");
        var capacity = InputHelper.ReadOptionalInt($"Capacitate ({ev.Capacity}): ", min: 1);

        if (title != null) ev.Title = title;
        if (category != null) ev.Category = category;
        if (date != null) ev.Date = date.Value;
        if (location != null) ev.Location = location;
        if (description != null) ev.Description = description;
        if (capacity != null) ev.Capacity = capacity.Value;

        // fara enum: setam status ca text
        ev.Status = "Modificat";

        _db.Save(_data);
    }

    public void DeleteEvent()
    {
        PrintAllEvents();
        var id = InputHelper.ReadInt("ID eveniment de sters: ", min: 1);

        var ev = GetById(id);
        if (ev == null)
        {
            Console.WriteLine("Nu exista eveniment cu acest ID.");
            return;
        }

        _data.Events.Remove(ev);

        // optional: stergem si achizitiile legate de acel eveniment
        _data.Purchases.RemoveAll(p => p.EventId == id);

        _db.Save(_data);
    }

    public void ChangeEventStatus()
    {
        PrintAllEvents();
        var id = InputHelper.ReadInt("ID eveniment: ", min: 1);

        var ev = GetById(id);
        if (ev == null)
        {
            Console.WriteLine("Nu exista eveniment cu acest ID.");
            return;
        }

        Console.WriteLine("1) Programat");
        Console.WriteLine("2) Modificat");
        Console.WriteLine("3) Anulat");
        var c = InputHelper.ReadInt("Status nou: ", min: 1, max: 3);

        if (c == 1) ev.Status = "Programat";
        if (c == 2) ev.Status = "Modificat";
        if (c == 3) ev.Status = "Anulat";

        _db.Save(_data);
    }

    public void ManageTicketTypes()
    {
        PrintAllEvents();
        var eventId = InputHelper.ReadInt("ID eveniment: ", min: 1);

        var ev = GetById(eventId);
        if (ev == null)
        {
            Console.WriteLine("Nu exista eveniment cu acest ID.");
            return;
        }

        Console.WriteLine($"=== Tipuri bilete pentru {ev.Title} ===");
        PrintTicketTypes(ev);

        Console.WriteLine("1) Adauga tip bilet");
        Console.WriteLine("2) Modifica tip bilet");
        Console.WriteLine("3) Sterge tip bilet");
        Console.Write("Alege: ");
        var c = Console.ReadLine();

        if (c == "1")
        {
            var name = InputHelper.ReadString("Nume tip: ");
            var price = InputHelper.ReadDecimal("Pret: ", min: 0);
            var cap = InputHelper.ReadInt("Capacitate tip: ", min: 1);

            ev.TicketTypes.Add(new TicketType(_data.NextTicketTypeId++, name, price, cap));
            _db.Save(_data);
        }
        else if (c == "2")
        {
            var id = InputHelper.ReadInt("ID tip bilet: ", min: 1);
            var tt = ev.GetTicketType(id);
            if (tt == null)
            {
                Console.WriteLine("Nu exista tip bilet cu acest ID.");
                return;
            }

            Console.WriteLine("Lasa gol ca sa pastrezi valoarea veche.");
            var name = InputHelper.ReadOptionalString($"Nume ({tt.Name}): ");
            var price = InputHelper.ReadOptionalDecimal($"Pret ({tt.Price}): ", min: 0);
            var cap = InputHelper.ReadOptionalInt($"Capacitate ({tt.Capacity}): ", min: 1);

            if (name != null) tt.Name = name;
            if (price != null) tt.Price = price.Value;
            if (cap != null) tt.Capacity = cap.Value;

            _db.Save(_data);
        }
        else if (c == "3")
        {
            var id = InputHelper.ReadInt("ID tip bilet: ", min: 1);
            var tt = ev.GetTicketType(id);
            if (tt == null)
            {
                Console.WriteLine("Nu exista tip bilet cu acest ID.");
                return;
            }

            if (tt.Sold > 0)
            {
                Console.WriteLine("Nu poti sterge un tip de bilet care are deja vanzari.");
                return;
            }

            ev.TicketTypes.Remove(tt);
            _db.Save(_data);
        }
    }

    public void PrintTicketTypes(Event ev)
    {
        if (ev.TicketTypes.Count == 0)
        {
            Console.WriteLine("(nu exista tipuri de bilete)");
            return;
        }

        foreach (var t in ev.TicketTypes)
            Console.WriteLine(t);
    }

    public void PrintSalesForEvent()
    {
        PrintAllEvents();
        var id = InputHelper.ReadInt("ID eveniment: ", min: 1);

        var ev = GetById(id);
        if (ev == null)
        {
            Console.WriteLine("Nu exista eveniment cu acest ID.");
            return;
        }

        Console.WriteLine("=== Situatie vanzari ===");
        Console.WriteLine(ev);
        PrintTicketTypes(ev);
        Console.WriteLine($"Total vandute: {ev.TotalSold()} / {ev.Capacity}");
        Console.WriteLine($"Total disponibile (pe eveniment): {ev.TotalAvailable()}");
    }

    public void SearchEvents()
    {
        Console.WriteLine("=== Cautare evenimente ===");
        Console.WriteLine("Lasa gol daca nu vrei filtrul respectiv.");

        var dateStr = InputHelper.ReadOptionalString("Data (yyyy-MM-dd): ");
        DateTime? date = null;
        if (!string.IsNullOrWhiteSpace(dateStr))
        {
            if (DateTime.TryParse(dateStr, out var d))
                date = d.Date;
        }

        var location = InputHelper.ReadOptionalString("Locatie contine: ");
        var category = InputHelper.ReadOptionalString("Categorie contine: ");

        var results = new List<Event>();

        foreach (var e in _data.Events)
        {
            bool ok = true;

            if (date != null && e.Date.Date != date.Value)
                ok = false;

            if (!string.IsNullOrWhiteSpace(location) &&
                !e.Location.Contains(location, StringComparison.OrdinalIgnoreCase))
                ok = false;

            if (!string.IsNullOrWhiteSpace(category) &&
                !e.Category.Contains(category, StringComparison.OrdinalIgnoreCase))
                ok = false;

            if (ok)
                results.Add(e);
        }

        Console.WriteLine("=== Rezultate ===");
        if (results.Count == 0)
        {
            Console.WriteLine("(nimic gasit)");
            return;
        }

        foreach (var e in results)
            Console.WriteLine(e);
    }

    public void PrintEventDetails()
    {
        PrintAllEvents();
        var id = InputHelper.ReadInt("ID eveniment: ", min: 1);

        var ev = GetById(id);
        if (ev == null)
        {
            Console.WriteLine("Nu exista eveniment cu acest ID.");
            return;
        }

        Console.WriteLine("=== Detalii eveniment ===");
        Console.WriteLine(ev);
        Console.WriteLine("Descriere: " + ev.Description);
        Console.WriteLine("Tipuri bilete:");
        PrintTicketTypes(ev);
    }
}
