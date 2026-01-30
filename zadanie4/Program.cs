namespace zadanie4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj zdanie:");
        string zdanie = Console.ReadLine() ?? "";

        int liczbaSlow = LiczSlowa(zdanie);
        Console.WriteLine($"Liczba słów wynosi: {liczbaSlow}");
    }

    public static int LiczSlowa(string zdanie)
    {
        if (string.IsNullOrWhiteSpace(zdanie))
        {
            return 0;
        }

        string[] slowa = zdanie.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return slowa.Length;
    }
}

