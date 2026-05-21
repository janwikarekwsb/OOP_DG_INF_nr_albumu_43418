liczbaC = 0
liczbaF = 0
wynik = 0
konwerter = ""

print("Witaj w konwerterze temperatur Celcjusz - Fahrenheit")
print("Wpisz C by skonwertować na Celcjusze lub F by skonwertować na Fahrenheity")

konwerter = input()

if konwerter == "C":
    print("Podaj wartość w Fahrenheitach")
    liczbaF = float(input())
    wynik = (liczbaF - 32) / 1.8
    print(f"Wartość w Celcjuszach to:{wynik}")

elif konwerter == "F":
    print("Podaj wartość w Celcjuszach")
    liczbaC = float(input())
    wynik = (liczbaC + 32) * 1.8
    print(f"Wartość w Fahrenheitach to:{wynik}")

else:
    print("Wybierz C lub F (Tylko duże litery)")