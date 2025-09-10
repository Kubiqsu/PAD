using System;

class Kalkulator
{
    static void Main()
    {
        Console.WriteLine("Prosty kalkulator");
        Console.WriteLine("Wpisz działanie w formacie: liczba operator liczba (np. 3 + 5)");

        Console.Write("Twoje działanie: ");
        string input = Console.ReadLine();

        // Dzielimy input na części (liczba operator liczba)
        string[] parts = input.Split(' ');

        if (parts.Length != 3)
        {
            Console.WriteLine("Błędny format. Użyj formatu: liczba operator liczba");
            return;
        }

        double liczba1, liczba2;
        if (!double.TryParse(parts[0], out liczba1) || !double.TryParse(parts[2], out liczba2))
        {
            Console.WriteLine("Nieprawidłowe liczby.");
            return;
        }

        string operacja = parts[1];
        double wynik = 0;
        bool poprawnaOperacja = true;

        switch (operacja)
        {
            case "+":
                wynik = liczba1 + liczba2;
                break;
            case "-":
                wynik = liczba1 - liczba2;
                break;
            case "*":
                wynik = liczba1 * liczba2;
                break;
            case "/":
                if (liczba2 != 0)
                {
                    wynik = liczba1 / liczba2;
                }
                else
                {
                    Console.WriteLine("Błąd: Nie można dzielić przez zero.");
                    poprawnaOperacja = false;
                }
                break;
            default:
                Console.WriteLine("Nieznany operator. Użyj +, -, * lub /");
                poprawnaOperacja = false;
                break;
        }

        if (poprawnaOperacja)
        {
            Console.WriteLine($"Wynik: {wynik}");
        }
    }
}
