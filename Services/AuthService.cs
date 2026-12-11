using EventTicketSystem.Models;
using EventTicketSystem.Persistence;

namespace EventTicketSystem.Services;

public class AuthService
{
    private readonly AppData _data;
    private readonly JsonDatabase _db;

    public AuthService(AppData data, JsonDatabase db)
    {
        _data = data;
        _db = db;
    }

    public User? Login()
    {
        Console.Write("Username: ");
        var u = Console.ReadLine() ?? "";

        Console.Write("Password: ");
        var p = Console.ReadLine() ?? "";

        foreach (var user in _data.Users)
        {
            if (user.Username == u && user.Password == p)
                return user;
        }

        return null;
    }
    
    public void RegisterClientMenu()
    {
        Console.Write("Username nou: ");
        var u = Console.ReadLine() ?? "";

        Console.Write("Password nou: ");
        var p = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
        {
            Console.WriteLine("Username/Password nu pot fi goale.");
            return;
        }

        // verificare simpla sa nu existe deja username
        foreach (var user in _data.Users)
        {
            if (user.Username == u)
            {
                Console.WriteLine("Exista deja un utilizator cu acest username.");
                return;
            }
        }

        _data.Users.Add(new User(_data.NextUserId++, u.Trim(), p.Trim(), "Client"));
        _db.Save(_data);
    }
}
