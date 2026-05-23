def zadanie_1():
    print("\n--- Zadanie 1: Prosty kalkulator dwóch liczb ---")
    try:
        num1 = float(input("Podaj pierwszą liczbę: "))
        num2 = float(input("Podaj drugą liczbę: "))
        operacja = input("Wybierz operację (+, -, *, /): ").strip()

        if operacja == '+':
            wynik = num1 + num2
        elif operacja == '-':
            wynik = num1 - num2
        elif operacja == '*':
            wynik = num1 * num2
        elif operacja == '/':
            if num2 == 0:
                print("Błąd: Nie można dzielić przez zero!")
                return
            wynik = num1 / num2
        else:
            print("Niepoprawny znak operacji.")
            return

        print(f"Wynik: {wynik}")
    except ValueError:
        print("Błąd: Wprowadzono niepoprawną liczbę.")


def zadanie_2():
    print("\n--- Zadanie 2: Konwerter temperatur ---")
    kierunek = input("Wybierz kierunek (C - z Celsjusza na Fahrenheit, F - z Fahrenheita na Celsjusza): ").strip().upper()
    
    if kierunek != 'C' and kierunek != 'F':
        print("Niepoprawny wybór.")
        return

    try:
        temp = float(input("Podaj wartość temperatury: "))
        
        if kierunek == 'C':
            wynik = temp * 1.8 + 32
            print(f"{temp}°C = {wynik}°F")
        elif kierunek == 'F':
            wynik = (temp - 32) / 1.8
            print(f"{temp}°F = {wynik}°C")
    except ValueError:
        print("Błąd: Wprowadzono niepoprawną wartość temperatury.")


def zadanie_3():
    print("\n--- Zadanie 3: Średnia ocen ucznia ---")
    try:
        liczba_ocen = int(input("Podaj liczbę ocen: "))
        if liczba_ocen <= 0:
            print("Liczba ocen musi być większa od 0.")
            return

        suma = 0
        for i in range(liczba_ocen):
            ocena = float(input(f"Podaj ocenę {i + 1} (skala 1-6): "))
            if ocena < 1 or ocena > 6:
                print("Ocena poza skalą 1-6! Uruchom program ponownie.")
                return
            suma += ocena

        srednia = suma / liczba_ocen
        print(f"Średnia: {srednia:.2f}")

        if srednia >= 3.0:
            print("Uczeń zdał.")
        else:
            print("Uczeń nie zdał.")
    except ValueError:
        print("Błąd: Wprowadzono niepoprawne dane.")


def main():
    while True:
        print("\n===== MENU GŁÓWNE =====")
        print("1. Zadanie 1: Kalkulator")
        print("2. Zadanie 2: Konwerter temperatur")
        print("3. Zadanie 3: Średnia ocen")
        print("0. Wyjście")
        
        wybor = input("Wybierz zadanie (0-3): ").strip()
        
        if wybor == '1':
            zadanie_1()
        elif wybor == '2':
            zadanie_2()
        elif wybor == '3':
            zadanie_3()
        elif wybor == '0':
            print("Koniec programu.")
            break
        else:
            print("Niepoprawny wybór, spróbuj ponownie.")

if __name__ == "__main__":
    main()
