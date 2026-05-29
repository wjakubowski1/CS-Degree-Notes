using System;

namespace KalkulatorFigur
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1 - Pole kwadratu");
                Console.WriteLine("2 - Pole prostokąta");
                Console.WriteLine("3 - Wyjście");
                Console.Write("Wybierz opcję: ");

                string wyborTekst = Console.ReadLine();
                int wybor;

                // Jeśli użytkownik wpisze np. "A", program się nie wywali, tylko wejdzie w ifa
                if (!int.TryParse(wyborTekst, out wybor))
                {
                    Console.WriteLine("Błąd: Podaj poprawną cyfrę!");
                    continue; // Przerywa obecny obrót pętli i wraca na jej początek
                }

                // Nasz switch do obsługi menu
                switch (wybor)
                {
                    case 1:
                        Console.WriteLine("Wybrano kwadrat.");
                        Console.Write("Podaj długość boku 'a': ");
                        string dlBoku = Console.ReadLine();
                        
                        if(!double.TryParse(dlBoku, out double bokA))
                        {
                            Console.WriteLine("Błąd: Podaj poprawną liczbę!");
                            continue;
                        }
                        
                        // Do obliczeń używamy zmiennej 'bokA' (typu double), a nie 'dlBoku' (typu string)
                        double pole1 = bokA * bokA;
                        Console.WriteLine($"Pole kwadratu o boku {bokA} wynosi: {pole1}");
                        break;

                    case 2:
                        Console.WriteLine("Wybrano prostokąt.");
                        Console.Write("Podaj długość boku 'a': ");
                        string dlBoku1 = Console.ReadLine();
                        
                        if(!double.TryParse(dlBoku1, out double bokA1))
                        {
                            Console.WriteLine("Błąd: Podaj poprawną liczbę!");
                            continue;
                        }

                        Console.Write("Podaj długość boku 'b': ");
                        string dlBoku2 = Console.ReadLine();
                        
                        if(!double.TryParse(dlBoku2, out double bokA2))
                        {
                            Console.WriteLine("Błąd: Podaj poprawną liczbę!");
                            continue;
                        }
                        
                        double pole2 = bokA1 * bokA2;
                        Console.WriteLine($"Pole prostokąta o bokach {bokA1} i {bokA2} wynosi: {pole2}");
                        break;

                    case 3:
                        Console.WriteLine("Koniec programu.");
                        return; // Wychodzi z metody Main, czyli zamyka program

                    default:
                        Console.WriteLine("Nie ma takiej opcji w menu.");
                        break;
                }
            }
        }
    }
}