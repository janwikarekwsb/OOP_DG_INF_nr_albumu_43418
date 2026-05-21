liczba1 = 0
liczba2 = 0
wynik = 0
operacja = 0

print("Witaj w kalkulatorze!")
print("Podaj pierwszą liczbę:")
liczba1 = float(input())

print("Podaj drugą liczbę:")
liczba2 = float(input())

print("1. Dodaj liczby 2. Odejmij liczby 3. Pomnóż liczby 4. Podziel liczby")
operacja = int(input())

if operacja == 1:
    wynik = liczba1 + liczba2
    print(f"Wynik dodawania: {wynik}")

elif operacja == 2:
    wynik = liczba1 - liczba2
    print(f"Wynik odejmowania: {wynik}")

elif operacja == 3:
    wynik = liczba1 * liczba2
    print(f"Wynik mnożenia: {wynik}")

elif operacja == 4:
    wynik = liczba1 / liczba2
    print(f"Wynik dzielenia: {wynik}")

else:
    print("Podaj działanie w przedziale 1-4")