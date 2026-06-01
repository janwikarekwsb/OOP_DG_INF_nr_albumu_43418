using System;

public class Food 
{
    public string Nazwa { get; set; }
    public int ZmniejszaGlod { get; set; }

    public Food(string nazwa, int zmniejszaGlod)
    {
        Nazwa = nazwa;
        ZmniejszaGlod = zmniejszaGlod;
    }
}

public class Toy 
{
    public string Nazwa { get; set; }
    public int DodajeZabawe { get; set; }
    public int ZabieraEnergie { get; set; }

    public Toy(string nazwa, int dodajeZabawe, int zabieraEnergie)
    {
        Nazwa = nazwa;
        DodajeZabawe = dodajeZabawe;
        ZabieraEnergie = zabieraEnergie;
    }
}

public class Status 
{
    public int Glod { get; set; }
    public int Zabawa { get; set; }
    public int Energia { get; set; }

    public Status()
    {
        Glod = 50;
        Zabawa = 50;
        Energia = 50;
    }

    public void PokazStatus()
    {
        Console.WriteLine($"Glod: {Glod}/100");
        Console.WriteLine($"Zabawa: {Zabawa}/100");
        Console.WriteLine($"Energia: {Energia}/100");
    }

    public void UplywCzasu()
    {
        Glod = Glod + 5;
        Zabawa = Zabawa - 3;
        Energia = Energia - 2;

        PoprawZakres();
    }

    public void PoprawZakres()
    {
        if (Glod < 0)
        {
            Glod = 0;
        }

        if (Glod > 100)
        {
            Glod = 100;
        }

        if (Zabawa < 0)
        {
            Zabawa = 0;
        }

        if (Zabawa > 100)
        {
            Zabawa = 100;
        }

        if (Energia < 0)
        {
            Energia = 0;
        }

        if (Energia > 100)
        {
            Energia = 100;
        }
    }
}

public class Pet 
{
    public string Imie { get; set; }
    public string Gatunek { get; set; }
    public Status Stan { get; set; }

    public Pet(string imie, string gatunek)
    {
        Imie = imie;
        Gatunek = gatunek;
        Stan = new Status();
    }

    public void PokazInfo()
    {
        Console.WriteLine($"Imie zwierzatka: {Imie}");
        Console.WriteLine($"Gatunek: {Gatunek}");
        Stan.PokazStatus();
    }

    public void Karm(Food food)
    {
        Console.WriteLine($"{Imie} zjadl: {food.Nazwa}");

        Stan.Glod = Stan.Glod - food.ZmniejszaGlod;
        Stan.Energia = Stan.Energia + 5;

        Stan.UplywCzasu();
        Stan.PoprawZakres();
    }

    public void BawSie(Toy toy)
    {
        Console.WriteLine($"{Imie} bawi sie zabawka: {toy.Nazwa}");

        Stan.Zabawa = Stan.Zabawa + toy.DodajeZabawe;
        Stan.Energia = Stan.Energia - toy.ZabieraEnergie;

        Stan.UplywCzasu();
        Stan.PoprawZakres();
    }
}

class Program 
{
    static void Main() 
    {
        string imie;
        string gatunek;
        int wybor;
        int wyborJedzenia;
        int wyborZabawki;
        bool graDziala = true;

        Console.WriteLine("Witaj w grze Wirtualne Zwierzatko");
        Console.WriteLine("Podaj imie zwierzatka:");
        imie = Console.ReadLine();

        Console.WriteLine("Podaj gatunek zwierzatka:");
        gatunek = Console.ReadLine();

        Pet pet1 = new Pet(imie, gatunek);

        Food karma = new Food("Karma", 25);
        Food przekaska = new Food("Przekaska", 10);

        Toy pilka = new Toy("Pilka", 20, 10);
        Toy pluszak = new Toy("Pluszak", 10, 5);

        while (graDziala == true)
        {
            Console.WriteLine("---");
            Console.WriteLine("Wybierz opcje:");
            Console.WriteLine("1. Nakarm zwierzatko");
            Console.WriteLine("2. Pobaw sie ze zwierzatkiem");
            Console.WriteLine("3. Pokaz statystyki");
            Console.WriteLine("4. Zakoncz gre");

            if (!int.TryParse(Console.ReadLine(), out wybor))
            {
                Console.WriteLine("Wybierz ponownie");
                continue;
            }

            switch (wybor)
            {
                case 1:
                    Console.WriteLine("Wybierz jedzenie:");
                    Console.WriteLine("1. Karma");
                    Console.WriteLine("2. Przekaska");

                    if (!int.TryParse(Console.ReadLine(), out wyborJedzenia))
                    {
                        Console.WriteLine("Wybierz ponownie");
                        break;
                    }

                    if (wyborJedzenia == 1)
                    {
                        pet1.Karm(karma);
                    }
                    else if (wyborJedzenia == 2)
                    {
                        pet1.Karm(przekaska);
                    }
                    else
                    {
                        Console.WriteLine("Wybierz ponownie");
                    }

                    break;

                case 2:
                    Console.WriteLine("Wybierz zabawke:");
                    Console.WriteLine("1. Pilka");
                    Console.WriteLine("2. Pluszak");

                    if (!int.TryParse(Console.ReadLine(), out wyborZabawki))
                    {
                        Console.WriteLine("Wybierz ponownie");
                        break;
                    }

                    if (wyborZabawki == 1)
                    {
                        pet1.BawSie(pilka);
                    }
                    else if (wyborZabawki == 2)
                    {
                        pet1.BawSie(pluszak);
                    }
                    else
                    {
                        Console.WriteLine("Wybierz ponownie");
                    }

                    break;

                case 3:
                    pet1.PokazInfo();
                    break;

                case 4:
                    Console.WriteLine("Koniec gry");
                    graDziala = false;
                    break;

                default:
                    Console.WriteLine("Wybierz ponownie");
                    break;
            }
        }
    }
}