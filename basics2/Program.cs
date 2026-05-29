using System;
using System.Configuration.Assemblies;
using System.Data;
using System.IO; // System input oraz output

namespace AudytorHasel
{
    class Program
    {
        struct Uzytkownik
        {
            public string login; // Public bo wszystko poza main w C# jest prywatne
            public string haslo;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(new string('-', 53));
            Console.WriteLine("| Witam w Audytorze Haseł oraz Generatorze Raportów |");
            Console.WriteLine(new string('-', 53));

            // Tabela z 3 użytkownikami

            /* Pierwszy sposób na wprowadzenie nowego użytkownika
            Uzytkownik[] dane = new Uzytkownik[3];

            dane[0] = new Uzytkownik();
            dane[0].login = "admin";
            dane[0].haslo = "SilneHaslo123@";
            */

            // Drugi sposób (Łatwiejszy)
            Uzytkownik[] dane = new Uzytkownik[]
            {
                new Uzytkownik { login = "admin", haslo = "SilneHaslo123@" },
                new Uzytkownik { login = "test", haslo = "12345" },
                new Uzytkownik { login = "audytor", haslo = "BrakZnaku" }
            };

            foreach(Uzytkownik x in dane)
            {
                bool czyBezpieczne = WeryfikujHaslo(x.haslo, out string dlaczego);
                string linijkaDoRaportu;

                if (!czyBezpieczne) // Czyli jeśli nie jest True
                {
                    linijkaDoRaportu = $"Konto: {x.login} | Hasło odrzucone. Powód: {dlaczego}\n";
                }
                else
                {
                    linijkaDoRaportu = $"Konto: {x.login} | Hasło jest bezpieczne!\n";
                }

                // Wypisujemy wynik w konsoli
                Console.Write(linijkaDoRaportu);

                // Próbujemy zapisać tę samą linijkę do pliku
                try
                {
                    File.AppendAllText("raport.txt", linijkaDoRaportu);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[BŁĄD ZAPISU PLIKU DLA KONTA {x.login}]: {ex.Message}");
                }
            }
        }

        static bool WeryfikujHaslo(string haslo, out string powod)
        {
            if(haslo.Length < 8)
            {
                powod = "Zbyt krótkie (minimum 8 znaków)";
                return false; // Zwracamy fałsz, bo weryfikacja oblana
            }

            if(!haslo.Contains("!") && !haslo.Contains("@"))
            {
                powod = "Brak znaku specjalnego (! lub @)";
                return false;
            }

            // Jeśli żaden if wyżej się nie wykonał, hasło jest bezpieczne
            powod = "OK";
            return true;
        }
    }
}