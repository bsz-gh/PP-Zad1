using System;

namespace PodstawyProgramowania
{
    class Program
    {
        static void Main(string[] args)
        {
            bool uruchomiony = true;

            while (uruchomiony)
            {
                Console.WriteLine("\n===== MENU GŁÓWNE =====");
                Console.WriteLine("1. Zadanie 1: Kalkulator");
                Console.WriteLine("2. Zadanie 2: Konwerter temperatur");
                Console.WriteLine("3. Zadanie 3: Średnia ocen");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz zadanie (0-3): ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        Zadanie1();
                        break;
                    case "2":
                        Zadanie2();
                        break;
                    case "3":
                        Zadanie3();
                        break;
                    case "0":
                        Console.WriteLine("Koniec programu.");
                        uruchomiony = false;
                        break;
                    default:
                        Console.WriteLine("Niepoprawny wybór, spróbuj ponownie.");
                        break;
                }
            }
        }

        static void Zadanie1()
        {
            Console.WriteLine("\n--- Zadanie 1: Prosty kalkulator dwóch liczb ---");
            try
            {
                Console.Write("Podaj pierwszą liczbę: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Podaj drugą liczbę: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Wybierz operację (+, -, *, /): ");
                string operacja = Console.ReadLine().Trim();

                double wynik = 0;
                bool poprawnyOk = true;

                if (operacja == "+") wynik = num1 + num2;
                else if (operacja == "-") wynik = num1 - num2;
                else if (operacja == "*") wynik = num1 * num2;
                else if (operacja == "/")
                {
                    if (num2 == 0)
                    {
                        Console.WriteLine("Błąd: Nie można dzielić przez zero!");
                        poprawnyOk = false;
                    }
                    else wynik = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Niepoprawny znak operacji.");
                    poprawnyOk = false;
                }

                if (poprawnyOk)
                {
                    Console.WriteLine($"Wynik: {wynik}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Błąd: Wprowadzono niepoprawną liczbę.");
            }
        }

        static void Zadanie2()
        {
            Console.WriteLine("\n--- Zadanie 2: Konwerter temperatur ---");
            Console.Write("Wybierz kierunek (C - z Celsjusza na Fahrenheit, F - z Fahrenheita na Celsjusza): ");
            string kierunek = Console.ReadLine().Trim().ToUpper();

            if (kierunek != "C" && kierunek != "F")
            {
                Console.WriteLine("Niepoprawny wybór.");
                return;
            }

            try
            {
                Console.Write("Podaj wartość temperatur: ");
                double temp = Convert.ToDouble(Console.ReadLine());

                if (kierunek == "C")
                {
                    double wynik = temp * 1.8 + 32;
                    Console.WriteLine($"{temp}°C = {wynik}°F");
                }
                else if (kierunek == "F")
                {
                    double wynik = (temp - 32) / 1.8;
                    Console.WriteLine($"{temp}°F = {wynik}°C");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Błąd: Wprowadzono niepoprawną wartość.");
            }
        }

        static void Zadanie3()
        {
            Console.WriteLine("\n--- Zadanie 3: Średnia ocen ucznia ---");
            try
            {
                Console.Write("Podaj liczbę ocen: ");
                int liczbaOcen = Convert.ToInt32(Console.ReadLine());

                if (liczbaOcen <= 0)
                {
                    Console.WriteLine("Liczba ocen musi być większa od 0.");
                    return;
                }

                double suma = 0;

                for (int i = 0; i < liczbaOcen; i++)
                {
                    Console.Write($"Podaj ocenę {i + 1} (skala 1-6): ");
                    double ocena = Convert.ToDouble(Console.ReadLine());

                    if (ocena < 1 || ocena > 6)
                    {
                        Console.WriteLine("Ocena poza skalą 1-6! Przerwanie zadania.");
                        return;
                    }
                    suma += ocena;
                }

                double srednia = suma / liczbaOcen;
                Console.WriteLine($"Średnia: {srednia:F2}");

                if (srednia >= 3.0)
                {
                    Console.WriteLine("Uczeń zdał.");
                }
                else
                {
                    Console.WriteLine("Uczeń nie zdał.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Błąd: Wprowadzono niepoprawne dane.");
            }
        }
    }
}
