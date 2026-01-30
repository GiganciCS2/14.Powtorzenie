namespace zadanie3;

class Program
{
    static void Main(string[] args)
    {
        // Liczby można wylosować przez stronę: https://generujemy.pl/losowa_liczba
        int[] liczby = { 2, 90, -27, -88, 54, 96, 52, 43, 37, 97 };

        Console.WriteLine("\nPodpunkt a)\n");

        for (int i = 0; i < liczby.Length; i++)
        {
            Console.WriteLine($"Indeks {i}: {liczby[i]}");
        }

        Console.WriteLine("\nPodpunkt b)\n");

        int max = 0;
        for (int i = 0; i < liczby.Length; i++)
        {
            if (liczby[i] > max)
            {
                max = liczby[i];
            }
        }
        Console.WriteLine($"Największa wartość wynosi {max}");

        Console.WriteLine("\nPodpunkt c)\n");

        int min = 0;
        for (int i = 0; i < liczby.Length; i++)
        {
            if (liczby[i] < min)
            {
                min = liczby[i];
            }
        }
        Console.WriteLine($"Najmniejsza wartość wynosi {min}");

        Console.WriteLine("\nPodpunkt d)\n");

        float suma = 0f;
        float srednia = 0f;
        foreach (int liczba in liczby)
        {
            suma += liczba;
        }

        srednia = suma / liczby.Length;
        Console.WriteLine($"Średnia liczb w tablicy wynosi {srednia}");
    }
}
