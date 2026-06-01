class Food:
    def __init__(self, nazwa, zmniejszaGlod):
        self.nazwa = nazwa
        self.zmniejszaGlod = zmniejszaGlod


class Toy:
    def __init__(self, nazwa, dodajeZabawe, zabieraEnergie):
        self.nazwa = nazwa
        self.dodajeZabawe = dodajeZabawe
        self.zabieraEnergie = zabieraEnergie


class Status:
    def __init__(self):
        self.glod = 50
        self.zabawa = 50
        self.energia = 50

    def pokazStatus(self):
        print(f"Glod: {self.glod}/100")
        print(f"Zabawa: {self.zabawa}/100")
        print(f"Energia: {self.energia}/100")

    def uplywCzasu(self):
        self.glod = self.glod + 5
        self.zabawa = self.zabawa - 3
        self.energia = self.energia - 2

        self.poprawZakres()

    def poprawZakres(self):
        if self.glod < 0:
            self.glod = 0

        if self.glod > 100:
            self.glod = 100

        if self.zabawa < 0:
            self.zabawa = 0

        if self.zabawa > 100:
            self.zabawa = 100

        if self.energia < 0:
            self.energia = 0

        if self.energia > 100:
            self.energia = 100


class Pet:
    def __init__(self, imie, gatunek):
        self.imie = imie
        self.gatunek = gatunek
        self.stan = Status()

    def pokazInfo(self):
        print(f"Imie zwierzatka: {self.imie}")
        print(f"Gatunek: {self.gatunek}")
        self.stan.pokazStatus()

    def karm(self, food):
        print(f"{self.imie} zjadl: {food.nazwa}")

        self.stan.glod = self.stan.glod - food.zmniejszaGlod
        self.stan.energia = self.stan.energia + 5

        self.stan.uplywCzasu()
        self.stan.poprawZakres()

    def bawSie(self, toy):
        print(f"{self.imie} bawi sie zabawka: {toy.nazwa}")

        self.stan.zabawa = self.stan.zabawa + toy.dodajeZabawe
        self.stan.energia = self.stan.energia - toy.zabieraEnergie

        self.stan.uplywCzasu()
        self.stan.poprawZakres()


print("Witaj w grze Wirtualne Zwierzatko")
print("Podaj imie zwierzatka:")
imie = input()

print("Podaj gatunek zwierzatka:")
gatunek = input()

pet1 = Pet(imie, gatunek)

karma = Food("Karma", 25)
przekaska = Food("Przekaska", 10)

pilka = Toy("Pilka", 20, 10)
pluszak = Toy("Pluszak", 10, 5)

graDziala = True

while graDziala == True:
    print("---")
    print("Wybierz opcje:")
    print("1. Nakarm zwierzatko")
    print("2. Pobaw sie ze zwierzatkiem")
    print("3. Pokaz statystyki")
    print("4. Zakoncz gre")

    wyborTekst = input()

    if wyborTekst.isdigit() == False:
        print("Wybierz ponownie")
        continue

    wybor = int(wyborTekst)

    if wybor == 1:
        print("Wybierz jedzenie:")
        print("1. Karma")
        print("2. Przekaska")

        wyborJedzeniaTekst = input()

        if wyborJedzeniaTekst.isdigit() == False:
            print("Wybierz ponownie")
            continue

        wyborJedzenia = int(wyborJedzeniaTekst)

        if wyborJedzenia == 1:
            pet1.karm(karma)
        elif wyborJedzenia == 2:
            pet1.karm(przekaska)
        else:
            print("Wybierz ponownie")

    elif wybor == 2:
        print("Wybierz zabawke:")
        print("1. Pilka")
        print("2. Pluszak")

        wyborZabawkiTekst = input()

        if wyborZabawkiTekst.isdigit() == False:
            print("Wybierz ponownie")
            continue

        wyborZabawki = int(wyborZabawkiTekst)

        if wyborZabawki == 1:
            pet1.bawSie(pilka)
        elif wyborZabawki == 2:
            pet1.bawSie(pluszak)
        else:
            print("Wybierz ponownie")

    elif wybor == 3:
        pet1.pokazInfo()

    elif wybor == 4:
        print("Koniec gry")
        graDziala = False

    else:
        print("Wybierz ponownie")