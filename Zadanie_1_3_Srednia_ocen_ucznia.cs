using System;

class Oceny 
{
  static void Main() 
  {
    int iloscOcen;
    double ocena;
    double suma = 0;
    double srednia;
    
    Console.WriteLine("Witaj w liczeniu sredniej ucznia ");
    Console.WriteLine("Podaj ilosc ocen:");
    iloscOcen = int.Parse(Console.ReadLine());
    
    for (int i = 1; i <= iloscOcen; i++) {
        Console.WriteLine($"Podaj ocene numer {i}:");
        ocena = double.Parse(Console.ReadLine());
        suma = suma + ocena;
    }
    
    srednia = suma / iloscOcen;
    
    Console.WriteLine($"Srednia ocen ucznia wynosi: {srednia}");
    
    if (srednia >= 3.0) {
        Console.WriteLine("Uczen zaliczyl przedmiot");
    }
    else {
        Console.WriteLine("Uczen nie zaliczyl przedmiotu");
    }
  }
}