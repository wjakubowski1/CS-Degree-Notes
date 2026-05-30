using System;
using System.IO;
using System.Text; // Wymagane dla StringBuilder

namespace AnalizatorLogow
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine(" SYSTEM DETEKCJI WŁAMAŃ (IDS) - ANALIZA LOGÓW ");
            Console.WriteLine(new string('=', 50));

            // Symulujemy odczytanie całego pliku z logami za pomocą File.ReadAllText
            // Tutaj po prostu tworzymy string, w którym znaki nowej linii to '\n'
            string suroweLogi = "WARNING;192.168.1.15;Bledne haslo\n" +
                                "CRITICAL;10.0.5.99;Proba wstrzykniecia SQL\n" +
                                "INFO;192.168.1.20;Zalogowano poprawnie\n" +
                                "CRITICAL;10.0.5.99;Skanowanie portow";

            // Tniemy cały tekst na tablicę pojedynczych linijek (Rozcinanie tekstu)
            string[] linieLogow = suroweLogi.Split('\n');

            // Używamy StringBuilder do superwydajnego sklejania raportu
            StringBuilder raport = new StringBuilder();
            raport.AppendLine("--- RAPORT Z INCYDENTÓW ---");

            // Zmienna, którą będziemy modyfikować przez referencję (Musi być zainicjowana!)
            int globalneZagrozenie = 0; 

            // Przechodzimy przez każdą linijkę z logów
            foreach (string linia in linieLogow)
            {
                // Tniemy pojedynczą linię po średniku, żeby oddzielić: TYP ; IP ; KOMUNIKAT
                string[] dane = linia.Split(';');
                
                if (dane.Length < 3) continue; // Zabezpieczenie przed uszkodzoną linijką

                string typ = dane[0];
                string ip = dane[1];
                string komunikat = dane[2];

                // Modyfikacja łańcucha tekstu - poprawiamy brzydki zapis
                komunikat = komunikat.Replace("Bledne haslo", "Nieudana autoryzacja");

                // Filtrujemy tylko niebezpieczne zdarzenia
                if (typ == "CRITICAL" || typ == "WARNING")
                {
                    raport.AppendLine($"[!] {typ} z IP: {ip} | Szczegóły: {komunikat}");
                    
                    // Przekazujemy zmienną przez referencję, żeby metoda mogła ją powiększyć
                    AktualizujPoziomZagrozenia(ref globalneZagrozenie, typ);
                }
            }

            raport.AppendLine(new string('-', 30));
            raport.AppendLine($"OSTATECZNY POZIOM ZAGROŻENIA: {globalneZagrozenie} pkt.");

            // Kod nienadzorowany (Unsafe) - symulacja odczytu adresu w pamięci
            unsafe
            {
                int kodBledu = 404;
                int* wskaznik = &kodBledu;
                // Pobieramy fizyczny adres w pamięci i zamieniamy go na format szesnastkowy (:X)
                raport.AppendLine($"[DEBUG] Adres pamięci błędu: 0x{(long)wskaznik:X}");
            }

            // Wyświetlamy cały sklejony raport na ekranie
            Console.WriteLine(raport.ToString());

            // Zapisujemy z użyciem try-catch
            try
            {
                File.WriteAllText("Raport_IDS.txt", raport.ToString());
                Console.WriteLine("\n[SUKCES] Raport został zapisany do pliku Raport_IDS.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[BŁĄD KRYTYCZNY ZAPISU]: {ex.Message}");
            }
        }

        // Metoda, która modyfikuje wartość zmiennej oryginalnej dzięki modyfikatorowi 'ref'
        static void AktualizujPoziomZagrozenia(ref int aktualnyPoziom, string typZdarzenia)
        {
            if (typZdarzenia == "CRITICAL")
            {
                aktualnyPoziom += 10;
            }
            else if (typZdarzenia == "WARNING")
            {
                aktualnyPoziom += 3;
            }
        }
    }
}