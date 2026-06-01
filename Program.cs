using System.Data;
using System.Reflection.Metadata;

namespace pizzaRendeles
{
    public class Program
    {
        public List<Felhasznalo> FelhasznaloDb = new List<Felhasznalo>();
        public List<Felhasznalo> AdminDb = new List<Felhasznalo>();
        public List<Alapanyag> Raktar = new List<Alapanyag>();
        public List<Pizza> PizzaKinalat = new List<Pizza>();

        public Felhasznalo BejelentkezettFelhasznalo = null;
        public void Main(string[] args)
        {
            AdatbazisInicializalas();
            Fomenu();
        }

        public void AdatbazisInicializalas()
        {
            FelhasznaloDb.Add(new Felhasznalo { Nev = "felhasznalonev", Jelszo = "asd", IsAdmin = false });
            AdminDb.Add(new Felhasznalo { Nev = "admin", Jelszo = "admin", IsAdmin = true });

            Raktar.Add(new Alapanyag { Nev = "Tészta", Mennyiseg = 20 });
            Raktar.Add(new Alapanyag { Nev = "Paradicsomszósz", Mennyiseg = 25 });
            Raktar.Add(new Alapanyag { Nev = "Sajt", Mennyiseg = 40 });
            Raktar.Add(new Alapanyag { Nev = "Sonka", Mennyiseg = 25 });
            Raktar.Add(new Alapanyag { Nev = "Kukorica", Mennyiseg = 25 });
            Raktar.Add(new Alapanyag { Nev = "Kolbász", Mennyiseg = 10 });
            Raktar.Add(new Alapanyag { Nev = "Paprika", Mennyiseg = 5 });
            Raktar.Add(new Alapanyag { Nev = "Szalámi", Mennyiseg = 10 });
            Raktar.Add(new Alapanyag { Nev = "Bacon", Mennyiseg = 20 });
            Raktar.Add(new Alapanyag { Nev = "Hagyma", Mennyiseg = 10 });
            Raktar.Add(new Alapanyag { Nev = "Chilis Bab", Mennyiseg = 10 });
            Raktar.Add(new Alapanyag { Nev = "Ananász", Mennyiseg = 5 });

            PizzaKinalat.Add(new Pizza
            {
                Nev = "Sonkás Kukoricás pizza",
                Ar = 2750,
                Recept = new Dictionary<string, int> { { "Tészta", 1 }, { "Paradicsomszósz", 1 }, { "Sajt", 1 }, { "Kukorica", 1 } }

            });
            PizzaKinalat.Add(new Pizza
            {
                Nev = "Szalámis pizza",
                Ar = 3000,
                Recept = new Dictionary<string, int> { { "Tészta", 1 }, { "Paradicsomszósz", 1 }, { "Sajt", 1 }, { "Szalámi", 1 } }

            });
            PizzaKinalat.Add(new Pizza
            {
                Nev = "Magyaros pizza",
                Ar = 3300,
                Recept = new Dictionary<string, int> { { "Tészta", 1 }, { "Paradicsomszósz", 1 }, { "Sajt", 1 }, { "Bacon", 1 }, { "Kolbász", 1 }, { "Paprika", 1 }, { "Hagyma", 1 } }
            });
            PizzaKinalat.Add(new Pizza
            {
                Nev = "Mexikói pizza",
                Ar = 3400,
                Recept = new Dictionary<string, int> { { "Tészta", 1 }, { "Paradicsomszósz", 1 }, { "Sajt", 1 }, { "Kukorica", 1 }, { "Bacon", 1 }, { "Hagyma", 1 }, { "Chilis Bab", 1 } }
            });
            PizzaKinalat.Add(new Pizza
            {
                Nev = "Hawaii pizza",
                Ar = 3000,
                Recept = new Dictionary<string, int> { { "Tészta", 1 }, { "Paradicsomszósz", 1 }, { "Sajt", 1 }, { "Sonka", 1 }, { "Aananász", 1 } }
            });
        }
        public void Fomenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Pizza rendelő rendszer");
                Console.WriteLine(" 1. [F1] Belépés mint Felhasználó");
                Console.WriteLine(" 2. [F2] Belépés mint Admin");
                Console.WriteLine(" 3. [ESC] Kilépés a programból");

                ConsoleKeyInfo gomb = Console.ReadKey(true);

                if (gomb.Key == ConsoleKey.F1) LoginFelület(isAdminPage: false);
                else if (gomb.Key == ConsoleKey.F2) LoginFelület(isAdminPage: true);
                else if (gomb.Key == ConsoleKey.Escape) break;
            }
        }
        public void LoginFelület(bool isAdminPage)
        {
            Console.Clear();
            Console.WriteLine($"{(isAdminPage ? "ADMIN" : "FELHASZNÁLÓ")} BEJELENTKEZÉS");
            Console.Write("Felhasználónév: ");
            string nev = BiztonsagosBevitel(false);
            Console.Write("Jelszó: ");
            string jelszo = BiztonsagosBevitel(true);

            bool sikeres = Hitelesites(nev, jelszo, isAdminPage);

            if (sikeres)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nSikeres bejelentkezés! Nyomjon meg egy gombot a továbblépéshez...");
                Console.ResetColor();
                Console.ReadKey(true);

                if (isAdminPage) AdminMenu();
                else FelhasznaloMenu();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nHibás Felhasználónév vagy jelszó! Nyomjon meg egy gombot...");
                Console.ResetColor();
                Console.ReadKey(true);
            }
        }

        public bool Hitelesites(string nev, string jelszo, bool adminE)
        {
            var adatbazis = adminE ? AdminDb : FelhasznaloDb;
            var talalat = adatbazis.FirstOrDefault(f => f.Nev == nev && f.Jelszo == jelszo);

            if (talalat != null)
            {
                BejelentkezettFelhasznalo = talalat;
                return true;
            }
            return false;
        }
        public void FelhasznaloMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Üdvözlünk, {BejelentkezettFelhasznalo.Nev}! (Felhasználó Mód)\n");
                Console.WriteLine("Elérhető pizzáink:");

                for (int i = 0; i < PizzaKinalat.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {PizzaKinalat[i].Nev} - {PizzaKinalat[i].Ar} Ft");
                }
                Console.WriteLine("\n[ESC] Kijelentkezés");
                Console.WriteLine("Nyomja meg a pizza sorszámát (pl. 1, 2) a rendeléshez!");

                ConsoleKeyInfo gomb = Console.ReadKey(true);
                if (gomb.Key == ConsoleKey.Escape) break;

                if (char.IsDigit(gomb.KeyChar))
                {
                    int index = (int)char.GetNumericValue(gomb.KeyChar) - 1;
                    if (index >= 0 && index < PizzaKinalat.Count)
                    {
                        PizzaRendeles(PizzaKinalat[index]);
                    }
                }
            }
        }

        public void PizzaRendeles(Pizza pizza)
        {
            Console.Clear();
            Console.WriteLine($"Kiválasztott pizza: {pizza.Nev}");
            Console.Write("Hány darabot szeretne rendelni? (Nyomjon egy számot 1-9 között): ");

            ConsoleKeyInfo gomb = Console.ReadKey(true);
            if (!char.IsDigit(gomb.KeyChar)) return;

            int darab = (int)char.GetNumericValue(gomb.KeyChar);
            if (darab <= 0) return;

            Console.WriteLine(darab); 

            bool vanElegendo = true;
            foreach (var tétel in pizza.Recept)
            {
                var raktarElem = Raktar.FirstOrDefault(r => r.Nev == tétel.Key);
                int szuksegesMennyiseg = tétel.Value * darab;

                if (raktarElem == null || raktarElem.Mennyiseg < szuksegesMennyiseg)
                {
                    vanElegendo = false;
                    break;
                }
            }

            if (vanElegendo)
            {
                foreach (var tétel in pizza.Recept)
                {
                    var raktarElem = Raktar.First(r => r.Nev == tétel.Key);
                    raktarElem.Mennyiseg -= tétel.Value * darab;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nA rendelés sikeres! {darab} db {pizza.Nev} elkészült.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nSajnáljuk, nincs elegendő alapanyag a raktárban a rendeléshez!");
                Console.ResetColor();
            }

            Console.WriteLine("\nNyomjon meg egy gombot a visszatéréshez...");
            Console.ReadKey(true);
        }

        public void AdminMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Adminisztrációs felület ({BejelentkezettFelhasznalo.Nev})\n");
                Console.WriteLine("Aktuális raktárkészlet:");

                for (int i = 0; i < Raktar.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Raktar[i].Nev}: {Raktar[i].Mennyiseg} db");
                }

                Console.WriteLine("\n[ESC] Kijelentkezés");
                Console.WriteLine("Nyomja meg az alapanyag sorszámát a feltöltéshez!");

                ConsoleKeyInfo gomb = Console.ReadKey(true);
                if (gomb.Key == ConsoleKey.Escape) break;

                if (char.IsDigit(gomb.KeyChar))
                {
                    int index = (int)char.GetNumericValue(gomb.KeyChar) - 1;
                    if (index >= 0 && index < Raktar.Count)
                    {
                        RaktarFeltoltes(Raktar[index]);
                    }
                }
            }
        }

        public void RaktarFeltoltes(Alapanyag anyag)
        {
            Console.Clear();
            Console.WriteLine($"Alapanyag feltöltése: {anyag.Nev} (Jelenleg: {anyag.Mennyiseg} db)");
            Console.Write("Mennyit szeretne hozzáadni? (Nyomjon meg egy számot 1-9 között): ");

            ConsoleKeyInfo gomb = Console.ReadKey(true);
            if (!char.IsDigit(gomb.KeyChar)) return;

            int pluszMennyiseg = (int)char.GetNumericValue(gomb.KeyChar);

            anyag.Mennyiseg += pluszMennyiseg;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nSikeresen hozzáadva {pluszMennyiseg} db. Új mennyiség: {anyag.Mennyiseg} db");
            Console.ResetColor();

            Console.WriteLine("\nNyomjon meg egy gombot a visszatéréshez...");
            Console.ReadKey(true);
        }

        public string BiztonsagosBevitel(bool titkos)
        {
            string input = "";
            while (true)
            {
                ConsoleKeyInfo gomb = Console.ReadKey(true);

                if (gomb.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (gomb.Key == ConsoleKey.Backspace)
                {
                    if (input.Length > 0)
                    {
                        input = input.Substring(0, input.Length - 1);
                        Console.Write("\b \b"); 
                    }
                }
                else if (gomb.Key != ConsoleKey.Escape)
                {
                    input += gomb.KeyChar;
                    if (titkos) Console.Write("*");
                    else Console.Write(gomb.KeyChar);
                }
            }
            return input;
        }
    }
}
