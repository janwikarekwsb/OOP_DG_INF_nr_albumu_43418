using System;
using System.Collections.Generic;

namespace WypozyczalniaDVD
{
    abstract class Osoba
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }

        public Osoba(string imie, string nazwisko)
        {
            Imie = imie;
            Nazwisko = nazwisko;
        }

        public virtual string PokazDane()
        {
            return Imie + " " + Nazwisko;
        }
    }

    class Klient : Osoba
    {
        public int IdKlienta { get; set; }

        public Klient(int idKlienta, string imie, string nazwisko) : base(imie, nazwisko)
        {
            IdKlienta = idKlienta;
        }

        public override string PokazDane()
        {
            return "Klient: " + Imie + " " + Nazwisko + ", id klienta: " + IdKlienta;
        }
    }

    class Pracownik : Osoba
    {
        public int IdPracownika { get; set; }

        public Pracownik(int idPracownika, string imie, string nazwisko) : base(imie, nazwisko)
        {
            IdPracownika = idPracownika;
        }

        public override string PokazDane()
        {
            return IdPracownika + ". " + Imie + " " + Nazwisko;
        }
    }

    class Film
    {
        public int Id { get; set; }
        public string Tytul { get; set; }
        public string Gatunek { get; set; }
        public int Rok { get; set; }
        public decimal CenaWypozyczenia { get; set; }

        public bool CzyDostepny { get; private set; }

        public Film(int id, string tytul, string gatunek, int rok, decimal cenaWypozyczenia)
        {
            Id = id;
            Tytul = tytul;
            Gatunek = gatunek;
            Rok = rok;
            CenaWypozyczenia = cenaWypozyczenia;
            CzyDostepny = true;
        }

        public void Wypozycz()
        {
            if (CzyDostepny == false)
            {
                Console.WriteLine("Ten film jest juz wypozczony");
                return;
            }

            CzyDostepny = false;
        }

        public void Zwroc()
        {
            CzyDostepny = true;
        }

        public string PokazDane()
        {
            string status;

            if (CzyDostepny)
            {
                status = "Dostepny";
            }
            else
            {
                status = "Wypozyczony";
            }

            return Id + ". " + Tytul + ", " + Gatunek + ", " + Rok + ", "
                   + CenaWypozyczenia + " zl, " + status;
        }
    }

    class Wypozyczenie
    {
        public Film Film { get; set; }
        public Klient Klient { get; set; }
        public Pracownik Pracownik { get; set; }
        public DateTime DataWypozyczenia { get; set; }
        public DateTime? DataZwrotu { get; set; }

        public Wypozyczenie(Film film, Klient klient, Pracownik pracownik)
        {
            Film = film;
            Klient = klient;
            Pracownik = pracownik;
            DataWypozyczenia = DateTime.Now;
            DataZwrotu = null;
        }

        public bool CzyAktywne()
        {
            return DataZwrotu == null;
        }

        public void ZakonczWypozyczenie()
        {
            DataZwrotu = DateTime.Now;
            Film.Zwroc();
        }

        public string PokazDane()
        {
            string status;

            if (CzyAktywne())
            {
                status = "Aktywne";
            }
            else
            {
                status = "Zakonczone";
            }

            return Film.Tytul + ", " + Klient.PokazDane() + ", obsluguje pracownik: "
                   + Pracownik.Imie + " " + Pracownik.Nazwisko + ", "
                   + DataWypozyczenia.ToShortDateString() + ", " + status;
        }
    }

    class Wypozyczalnia
    {
        private List<Film> filmy = new List<Film>();
        private List<Wypozyczenie> wypozyczenia = new List<Wypozyczenie>();
        private List<Pracownik> pracownicy = new List<Pracownik>();

        private int kolejneIdKlienta = 1;

        public int PobierzKolejneIdKlienta()
        {
            int id = kolejneIdKlienta;
            kolejneIdKlienta++;
            return id;
        }

        public void DodajFilm(Film film)
        {
            filmy.Add(film);
        }

        public void DodajPracownika(Pracownik pracownik)
        {
            pracownicy.Add(pracownik);
        }

        public void DodajFilmyStartowe()
        {
            DodajFilm(new Film(1, "Diuna: Czesc druga", "Sci-Fi", 2024, 15));
            DodajFilm(new Film(2, "Listy do M. 5", "Komedia", 2022, 12));
            DodajFilm(new Film(3, "Planeta Singli", "Komedia romantyczna", 2016, 10));
            DodajFilm(new Film(4, "Pitbull. Nowe porzadki", "Sensacyjny", 2016, 13));
            DodajFilm(new Film(5, "Testosteron", "Komedia", 2007, 9));
        }

        public void DodajPracownikowStartowych()
        {
            DodajPracownika(new Pracownik(1, "Jan", "Brzechwa"));
            DodajPracownika(new Pracownik(2, "Piotr", "Rubik"));
        }

        public void PokazWszystkieFilmy()
        {
            Console.WriteLine();
            Console.WriteLine("Lista filmow:");

            if (filmy.Count == 0)
            {
                Console.WriteLine("Brak filmow w wypozyczalni");
                return;
            }

            foreach (Film film in filmy)
            {
                Console.WriteLine(film.PokazDane());
            }
        }

        public void PokazDostepneFilmy()
        {
            Console.WriteLine();
            Console.WriteLine("Dostepne filmy:");

            bool znaleziono = false;

            foreach (Film film in filmy)
            {
                if (film.CzyDostepny)
                {
                    Console.WriteLine(film.PokazDane());
                    znaleziono = true;
                }
            }

            if (znaleziono == false)
            {
                Console.WriteLine("Aktualnie nie ma dostepnych filmow");
            }
        }

        public void PokazPracownikow()
        {
            Console.WriteLine();
            Console.WriteLine("Lista pracownikow:");

            if (pracownicy.Count == 0)
            {
                Console.WriteLine("Brak pracownikow.");
                return;
            }

            foreach (Pracownik pracownik in pracownicy)
            {
                Console.WriteLine(pracownik.PokazDane());
            }
        }

        public Film ZnajdzFilmPoId(int id)
        {
            foreach (Film film in filmy)
            {
                if (film.Id == id)
                {
                    return film;
                }
            }

            return null;
        }

        public Pracownik ZnajdzPracownikaPoId(int id)
        {
            foreach (Pracownik pracownik in pracownicy)
            {
                if (pracownik.IdPracownika == id)
                {
                    return pracownik;
                }
            }

            return null;
        }

        public void UsunPracownika(int idPracownika)
        {
            Pracownik pracownik = ZnajdzPracownikaPoId(idPracownika);

            if (pracownik == null)
            {
                Console.WriteLine("Nie znaleziono pracownika o takim ID");
                return;
            }

            pracownicy.Remove(pracownik);
            Console.WriteLine("Pracownik zostal usuniety");
        }

        public void WypozyczFilm(int idFilmu, Klient klient, Pracownik pracownik)
        {
            Film film = ZnajdzFilmPoId(idFilmu);

            if (film == null)
            {
                Console.WriteLine("Nie znaleziono filmu o takim ID");
                return;
            }

            if (film.CzyDostepny == false)
            {
                Console.WriteLine("Ten film jest juz wypozyczony");
                return;
            }

            if (pracownik == null)
            {
                Console.WriteLine("Nie wybrano poprawnego pracownika");
                return;
            }

            film.Wypozycz();

            Wypozyczenie wypozyczenie = new Wypozyczenie(film, klient, pracownik);
            wypozyczenia.Add(wypozyczenie);

            Console.WriteLine("Film zostal wypozyczony");
        }

        public void ZwrocFilm(int idFilmu)
        {
            foreach (Wypozyczenie wypozyczenie in wypozyczenia)
            {
                if (wypozyczenie.Film.Id == idFilmu && wypozyczenie.CzyAktywne())
                {
                    wypozyczenie.ZakonczWypozyczenie();
                    Console.WriteLine("Film zostal zwrocony.");
                    return;
                }
            }

            Console.WriteLine("Nie znaleziono aktywnego wypozycznia");
        }

        public void PokazWypozyczenia()
        {
            Console.WriteLine();
            Console.WriteLine("Lista wypozyczen:");

            if (wypozyczenia.Count == 0)
            {
                Console.WriteLine("Brak wypozyczen");
                return;
            }

            foreach (Wypozyczenie wypozyczenie in wypozyczenia)
            {
                Console.WriteLine(wypozyczenie.PokazDane());
            }
        }

        public int PobierzKolejneIdFilmu()
        {
            int najwiekszeId = 0;

            foreach (Film film in filmy)
            {
                if (film.Id > najwiekszeId)
                {
                    najwiekszeId = film.Id;
                }
            }

            return najwiekszeId + 1;
        }

        public int PobierzKolejneIdPracownika()
        {
            int najwiekszeId = 0;

            foreach (Pracownik pracownik in pracownicy)
            {
                if (pracownik.IdPracownika > najwiekszeId)
                {
                    najwiekszeId = pracownik.IdPracownika;
                }
            }

            return najwiekszeId + 1;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Wypozyczalnia wypozyczalnia = new Wypozyczalnia();

            wypozyczalnia.DodajFilmyStartowe();
            wypozyczalnia.DodajPracownikowStartowych();

            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine();
                Console.WriteLine("Wypozyczalnia DVD");
                Console.WriteLine("1. Pokaz wszystkie filmy");
                Console.WriteLine("2. Pokaz dostepne filmy");
                Console.WriteLine("3. Dodaj nowy film");
                Console.WriteLine("4. Wypozycz film");
                Console.WriteLine("5. Zwroc film");
                Console.WriteLine("6. Pokaz wypozyczenia");
                Console.WriteLine("7. Pokaz pracownikow");
                Console.WriteLine("8. Dodaj pracownika");
                Console.WriteLine("9. Usun pracownika");
                Console.WriteLine("0. Wyjscie");
                Console.Write("Wybierz opcje: ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        wypozyczalnia.PokazWszystkieFilmy();
                        break;

                    case "2":
                        wypozyczalnia.PokazDostepneFilmy();
                        break;

                    case "3":
                        DodajNowyFilm(wypozyczalnia);
                        break;

                    case "4":
                        WypozyczFilm(wypozyczalnia);
                        break;

                    case "5":
                        ZwrocFilm(wypozyczalnia);
                        break;

                    case "6":
                        wypozyczalnia.PokazWypozyczenia();
                        break;

                    case "7":
                        wypozyczalnia.PokazPracownikow();
                        break;

                    case "8":
                        DodajPracownika(wypozyczalnia);
                        break;

                    case "9":
                        UsunPracownika(wypozyczalnia);
                        break;

                    case "0":
                        dziala = false;
                        Console.WriteLine("Koniec programu");
                        break;

                    default:
                        Console.WriteLine("Niepoprawna opcja, wybierz ponownie");
                        break;
                }
            }
        }

        static void DodajNowyFilm(Wypozyczalnia wypozyczalnia)
        {
            Console.Write("Podaj tytul filmu: ");
            string tytul = Console.ReadLine();

            Console.Write("Podaj gatunek filmu: ");
            string gatunek = Console.ReadLine();

            int rok = WczytajInt("Podaj rok filmu: ");
            decimal cena = WczytajDecimal("Podaj cene wypozyczenia: ");

            int id = wypozyczalnia.PobierzKolejneIdFilmu();

            Film film = new Film(id, tytul, gatunek, rok, cena);
            wypozyczalnia.DodajFilm(film);

            Console.WriteLine("Film zostal dodany do wypozyczalni");
        }

        static void WypozyczFilm(Wypozyczalnia wypozyczalnia)
        {
            wypozyczalnia.PokazDostepneFilmy();

            int idFilmu = WczytajInt("Podaj ID filmu do wypozyczenia: ");

            Console.Write("Podaj imie klienta: ");
            string imie = Console.ReadLine();

            Console.Write("Podaj nazwisko klienta: ");
            string nazwisko = Console.ReadLine();

            int idKlienta = wypozyczalnia.PobierzKolejneIdKlienta();
            Klient klient = new Klient(idKlienta, imie, nazwisko);

            wypozyczalnia.PokazPracownikow();
            int idPracownika = WczytajInt("Podaj ID pracownika obslugujacego wypozyczenie: ");

            Pracownik pracownik = wypozyczalnia.ZnajdzPracownikaPoId(idPracownika);

            Console.WriteLine("Dane osob w wypozyczeniu:");

            List<Osoba> osoby = new List<Osoba>();
            osoby.Add(klient);

            if (pracownik != null)
            {
                osoby.Add(pracownik);
            }

            foreach (Osoba osoba in osoby)
            {
                Console.WriteLine(osoba.PokazDane());
            }

            wypozyczalnia.WypozyczFilm(idFilmu, klient, pracownik);
        }

        static void ZwrocFilm(Wypozyczalnia wypozyczalnia)
        {
            int id = WczytajInt("Podaj ID filmu do zwrotu: ");
            wypozyczalnia.ZwrocFilm(id);
        }

        static void DodajPracownika(Wypozyczalnia wypozyczalnia)
        {
            Console.Write("Podaj imie pracownika: ");
            string imie = Console.ReadLine();

            Console.Write("Podaj nazwisko pracownika: ");
            string nazwisko = Console.ReadLine();

            int id = wypozyczalnia.PobierzKolejneIdPracownika();

            Pracownik pracownik = new Pracownik(id, imie, nazwisko);
            wypozyczalnia.DodajPracownika(pracownik);

            Console.WriteLine("Pracownik zostal dodany");
        }

        static void UsunPracownika(Wypozyczalnia wypozyczalnia)
        {
            wypozyczalnia.PokazPracownikow();

            int id = WczytajInt("Podaj ID pracownika do usuniecia: ");
            wypozyczalnia.UsunPracownika(id);
        }

        static int WczytajInt(string komunikat)
        {
            int liczba;

            while (true)
            {
                Console.Write(komunikat);
                string tekst = Console.ReadLine();

                if (int.TryParse(tekst, out liczba))
                {
                    return liczba;
                }

                Console.WriteLine("Podano zla wartosc, wpisz liczbe");
            }
        }

        static decimal WczytajDecimal(string komunikat)
        {
            decimal liczba;

            while (true)
            {
                Console.Write(komunikat);
                string tekst = Console.ReadLine();

                if (decimal.TryParse(tekst, out liczba))
                {
                    return liczba;
                }

                Console.WriteLine("Podano zla wartosc, wpisz liczbe");
            }
        }
    }
}