namespace EventTicketSystem.Utils;

public static class InputHelper
{
    public static void Pause(string msg = "Apasa Enter pentru a continua...")
    {
        Console.WriteLine(msg);
        Console.ReadLine();
    }

    public static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s= Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
                return s.Trim();
            Console.WriteLine("Valoare invalida. Incearca din nou.");
        }
    }

    public static string? ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s))
            return null;
        return s.Trim();
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();

            if (int.TryParse(s, out var val))
            {
                if (val >= min && val <= max)
                    return val;
            }

            Console.WriteLine("Numar invalid. Incearca din nou.");
        }
    }

    public static int? ReadOptionalInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s))
            return null;

        if (int.TryParse(s, out var val) && val >= min && val <= max)
            return val;

        Console.WriteLine("Valoare invalida. Se pastreaza valoarea veche.");
        return null;
    }

    public static decimal ReadDecimal(string prompt, decimal min = decimal.MinValue, decimal max = decimal.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();

            if (decimal.TryParse(s, out var val))
            {
                if (val >= min && val <= max)
                    return val;
            }

            Console.WriteLine("Numar invalid. Incearca din nou.");
        }
    }

    public static decimal? ReadOptionalDecimal(string prompt, decimal min = decimal.MinValue, decimal max = decimal.MaxValue)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s))
            return null;

        if (decimal.TryParse(s, out var val) && val >= min && val <= max)
            return val;

        Console.WriteLine("Valoare invalida. Se pastreaza valoarea veche.");
        return null;
    }

    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();

            if (DateTime.TryParse(s, out var dt))
                return dt;

            Console.WriteLine("Data invalida. Exemplu: 2026-02-10 18:00");
        }
    }

    public static DateTime? ReadOptionalDateTime(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s))
            return null;

        if (DateTime.TryParse(s, out var dt))
            return dt;

        Console.WriteLine("Data invalida. Se pastreaza valoarea veche.");
        return null;
    }
}
