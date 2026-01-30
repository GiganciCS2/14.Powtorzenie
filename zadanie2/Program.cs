namespace zadanie2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj, ile posiadasz pieniędzy:");
        int ileKasy = int.TryParse(Console.ReadLine(), out ileKasy) ? ileKasy : 0;

        Console.WriteLine("Podaj, ile masz lat:");
        int wiek = int.TryParse(Console.ReadLine(), out wiek) ? wiek : 0;

        Weryfikuj(ileKasy, wiek);
    }

    public static void Weryfikuj(int kasa, int wiek)
    {
        if (kasa >= 20 && wiek >= 16)
        {
            Console.WriteLine("WYNIK: Możesz wejść na film. Miłego seansu!");
        }
        else if (kasa < 20 && wiek >= 16)
        {
            Console.WriteLine("WYNIK: Wiek się zgadza, ale masz za mało kasy! Poproś rodziców i możesz wejść!");
        }
        else if (kasa >= 20 && wiek < 16)
        {
            Console.WriteLine("WYNIK: Kasa się zgadza, ale jesteś nieco za młody/a! Wróć na seans, jak dorośniesz!");
        }
        else
        {
            Console.WriteLine($"WYNIK: Nie masz wystarczająco kasy oraz jesteś nieco za młody/a by wejść. Wróć za {16 - wiek} lat!");
        }
    }
}
