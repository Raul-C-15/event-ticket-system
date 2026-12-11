using EventTicketSystem.Models;
using EventTicketSystem.Persistence;
using EventTicketSystem.Services;
using EventTicketSystem.Utils;

namespace EventTicketSystem;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var db = new JsonDatabase("Data");
        var data = db.Load();
        
        var auth = new AuthService(data, db);
        var eventsService = new EventsService(data, db);
        var purchasesService = new PurchasesService(data, db, eventsService);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Sistem Evenimente & Bilete (Console) ===");
            Console.WriteLine("1) Login");
            Console.WriteLine("2) Register (Client)");
            Console.WriteLine("0) Iesire");
            Console.Write("Alege: ");

            var choice = Console.ReadLine();

            if (choice == "2")
            {
                auth.RegisterClientMenu();
                InputHelper.Pause("Cont creat. Acum te poti loga. Apasa Enter...");
                continue;
            }


            if (choice == "0")
                return;

            if (choice != "1")
                continue;

            var user = auth.Login();

            if (user == null)
            {
                InputHelper.Pause("Login esuat. Apasa Enter...");
                continue;
            }

            if (user.Role == "Organizer")
                OrganizerMenu(user, eventsService);
            else
                ClientMenu(user, eventsService, purchasesService);
        }
    }

    static void OrganizerMenu(User user, EventsService eventsService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Organizer: {user.Username} ===");
            Console.WriteLine("1) Lista evenimente");
            Console.WriteLine("2) Creeaza eveniment");
            Console.WriteLine("3) Modifica eveniment");
            Console.WriteLine("4) Sterge eveniment");
            Console.WriteLine("5) Tipuri bilete (adaugare/modificare/stergere)");
            Console.WriteLine("6) Situatie vanzari pentru un eveniment");
            Console.WriteLine("7) Schimba status eveniment (Programat/Modificat/Anulat)");
            Console.WriteLine("0) Logout");
            Console.Write("Alege: ");

            var c = Console.ReadLine();

            try
            {
                switch (c)
                {
                    case "1":
                        eventsService.PrintAllEvents();
                        InputHelper.Pause();
                        break;

                    case "2":
                        eventsService.CreateEvent();
                        InputHelper.Pause("Eveniment creat. Apasa Enter...");
                        break;

                    case "3":
                        eventsService.UpdateEventDetails();
                        InputHelper.Pause("Gata. Apasa Enter...");
                        break;

                    case "4":
                        eventsService.DeleteEvent();
                        InputHelper.Pause("Gata. Apasa Enter...");
                        break;

                    case "5":
                        eventsService.ManageTicketTypes();
                        InputHelper.Pause("Gata. Apasa Enter...");
                        break;

                    case "6":
                        eventsService.PrintSalesForEvent();
                        InputHelper.Pause();
                        break;

                    case "7":
                        eventsService.ChangeEventStatus();
                        InputHelper.Pause("Gata. Apasa Enter...");
                        break;

                    case "0":
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare: " + ex.Message);
                InputHelper.Pause();
            }
        }
    }

    static void ClientMenu(User user, EventsService eventsService, PurchasesService purchasesService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Client: {user.Username} ===");
            Console.WriteLine("1) Cauta evenimente");
            Console.WriteLine("2) Vezi detalii eveniment");
            Console.WriteLine("3) Cumpara bilete");
            Console.WriteLine("4) Biletele mele (active)");
            Console.WriteLine("5) Anuleaza bilet (din achizitii)");
            Console.WriteLine("6) Istoric achizitii");
            Console.WriteLine("0) Logout");
            Console.Write("Alege: ");

            var c = Console.ReadLine();

            try
            {
                switch (c)
                {
                    case "1":
                        eventsService.SearchEvents();
                        InputHelper.Pause();
                        break;

                    case "2":
                        eventsService.PrintEventDetails();
                        InputHelper.Pause();
                        break;

                    case "3":
                        purchasesService.BuyTickets(user);
                        InputHelper.Pause();
                        break;

                    case "4":
                        purchasesService.PrintMyTickets(user, onlyActive: true);
                        InputHelper.Pause();
                        break;

                    case "5":
                        purchasesService.CancelTicket(user);
                        InputHelper.Pause();
                        break;

                    case "6":
                        purchasesService.PrintMyTickets(user, onlyActive: false);
                        InputHelper.Pause();
                        break;

                    case "0":
                        return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare: " + ex.Message);
                InputHelper.Pause();
            }
        }
    }
}
