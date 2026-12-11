namespace EventTicketSystem.Models;

// un singur User, cu Role ca proprietate (Organizer/Client)
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = ""; // "Organizer" sau "Client"

    public User() { }

    public User(int id, string username, string password, string role)
    {
        Id = id;
        Username = username;
        Password = password;
        Role = role;
    }

    public override string ToString()
    {
        return $"{Id}) {Username} ({Role})";
    }
}
