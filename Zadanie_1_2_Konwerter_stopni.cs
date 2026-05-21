using System;

class Konwerter
{
    static void Main() 
    {
        double liczbaC;
        double liczbaF;
        double wynik;
        string konwerter;
        
        Console.WriteLine("Witaj w konwerterze temperatur Celcjusz - Fahrenheit");
        Console.WriteLine("Wpisz C by skonwertować na Celcjusze lub F by skonwertować na Fahrenheity");
        konwerter = Console.ReadLine();
        if (konwerter == "C")
        { 
            Console.WriteLine("Podaj wartość w Fahrenheitach");
            liczbaF = Convert.ToDouble(Console.ReadLine());
            wynik = (liczbaF - 32) / 1.8;
            Console.WriteLine($"Wartość w Celcjuszach to:{wynik}");
        }
        else if (konwerter == "F")
        { 
            Console.WriteLine("Podaj wartość w Celcjuszach");
            liczbaC = Convert.ToDouble(Console.ReadLine());
            wynik = (liczbaC + 32) * 1.8;
            Console.WriteLine($"Wartość w Fahrenheitach to:{wynik}");
        }
        else
        { 
            Console.WriteLine("Wybierz C lub F (Tylko duże litery)");
        }
}
}