using System;

class Kalkulator 
{
    static void Main() 
    {
        decimal liczba1;
        decimal liczba2;
        decimal wynik;
        int operacja;
        
        Console.WriteLine("Witaj w kalkulatorze!");
        Console.WriteLine("Podaj pierwszą liczbę:");
        liczba1 = decimal.Parse(Console.ReadLine());
        Console.WriteLine("Podaj drugą liczbę:");
        liczba2 = decimal.Parse(Console.ReadLine());
        Console.WriteLine("1. Dodaj liczby 2. Odejmij liczby 3. Pomnóż liczby 4. Podziel liczby");
        operacja = int.Parse(Console.ReadLine()); 

        if (operacja == 1)  
        { 
            wynik = liczba1 + liczba2; 
            Console.WriteLine($"Wynik dodawania: {wynik}");
        }
        else if (operacja == 2) 
        { 
            wynik = liczba1 - liczba2;
            Console.WriteLine($"Wynik odejmowania: {wynik}");
        }
        else if (operacja == 3) 
        { 
            wynik = liczba1 * liczba2; 
            Console.WriteLine($"Wynik mnożenia: {wynik}");
        }
        else if (operacja == 4) 
        { 
            wynik = liczba1 / liczba2; 
            Console.WriteLine($"Wynik dzielenia: {wynik}");
        }
        else 
        {
            Console.WriteLine("Podaj działanie w przedziale 1-4");
        }
    }
}
