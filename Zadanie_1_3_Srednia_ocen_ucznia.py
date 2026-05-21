iloscOcen = 0
ocena = 0
suma = 0
srednia = 0

print("Witaj w liczeniu sredniej ucznia ")
print("Podaj ilosc ocen:")
iloscOcen = int(input())

for i in range(1, iloscOcen + 1):
    print(f"Podaj ocene numer {i}:")
    ocena = float(input())
    suma = suma + ocena

srednia = suma / iloscOcen

print(f"Srednia ocen ucznia wynosi: {srednia}")

if srednia >= 3.0:
    print("Uczen zaliczyl przedmiot")
else:
    print("Uczen nie zaliczyl przedmiotu")