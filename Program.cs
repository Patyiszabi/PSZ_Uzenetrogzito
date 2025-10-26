using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace uzenetrogzito___PSZ
{
    /*Üzenetrögzítő kisprojekt
     * PSZ
     * 2025.10.22
     */
     
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Üzenetrögzítő ===");
                Console.WriteLine("1 - Telefonáló");
                Console.WriteLine("2 - Hívott fél");
                Console.WriteLine("\n0 - Kilépés");
                Console.Write("\nVálasszon egy menüpontot: ");
                string valasz = Console.ReadLine();

                if (valasz == "1") Telefonalo();
                else if (valasz == "2") HivottFel();
                else if (valasz == "0") break;
                else
                {
                    Console.WriteLine("Hibás választás! Nyomjon Entert...");
                    Console.ReadKey();
                }
            }
        }

        static void Telefonalo()
        {
            Console.Clear();
            Console.WriteLine("--- Telefonáló ---");
            Console.WriteLine("Mellékek:");
            Console.WriteLine("11 - titkárság");
            Console.WriteLine("14 - tanári");
            Console.WriteLine("15 - kollégium");
            Console.WriteLine("16 - könyvtár");
            Console.WriteLine("\n0  - vissza");
            Console.Write("\nVálasszon egy melléket: ");
            string mellek = Console.ReadLine();
            if (mellek == "0") return;

            if (mellek != "11" && mellek != "14" && mellek != "15" && mellek != "16")
            {
                Console.WriteLine("Nincs ilyen mellék! Nyomjon Entert...");
                Console.ReadKey();
                return;
            }

            Console.Write("\nNeve: ");
            string nev = Console.ReadLine();

            Console.Write("Üzenet: ");
            string uzenet = Console.ReadLine();

            string telefon = Telefonszam();
            string datum = DateTime.Now.ToString("yyyy.MM.dd. HH:mm:ss");

            string fajl = mellek + ".txt";
            int sorszam = 1;
            if (File.Exists(fajl))
            {
                sorszam = File.ReadAllLines(fajl).Length + 1;
            }

            string sor = sorszam + ";" + nev + ";" + uzenet + ";" + telefon + ";" + datum;
            File.AppendAllText(fajl, sor);

            Console.WriteLine("\nÜzenet elmentve!");
            Console.WriteLine("Telefonszám: " + telefon);
            Console.WriteLine("Dátum: " + datum);
            Console.WriteLine("\nNyomjon Entert a visszalépéshez...");
            Console.ReadKey();
        }

        static void HivottFel()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Hívott fél ---");
                Console.WriteLine("11 - titkárság");
                Console.WriteLine("14 - tanári");
                Console.WriteLine("15 - kollégium");
                Console.WriteLine("16 - könyvtár");
                Console.WriteLine("1  - összes üzenet");
                Console.WriteLine("\n0  - vissza");
                Console.Write("\nVálasszon egy opciót: ");
                string valasz = Console.ReadLine();

                string[] mellekek = { "11", "14", "15", "16" };

                if (valasz == "0") break;

                if (valasz == "1")
                {
                    foreach (string m in mellekek)
                    {
                        Console.Clear();
                        Uzenetek_megjelenitese(m);
                        File.WriteAllText(m + ".txt", "");
                        Console.WriteLine("Nyomjon Entert a következőhöz...");
                        Console.ReadKey();
                    }
                }
                else if (Array.Exists(mellekek, x => x == valasz))
                {
                    Console.Clear();
                    Uzenetek_megjelenitese(valasz);
                    File.WriteAllText(valasz + ".txt", "");
                    Console.WriteLine("\nNyomjon Entert a visszalépéshez...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Nincs ilyen mellék! Nyomjon Entert...");
                    Console.ReadKey();
                }
            }
        }

        static void Uzenetek_megjelenitese(string mellek)
        {
            string fajl = mellek + ".txt";
            Console.WriteLine("Üzenetek (" + mellek + "):\n");

            if (!File.Exists(fajl) || File.ReadAllText(fajl).Trim() == "")
            {
                Console.WriteLine("Nincs új üzenet.\n");
                return;
            }

            string[] sorok = File.ReadAllLines(fajl);
            foreach (string s in sorok)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine();
        }

        static string Telefonszam()
        {
            Random rnd = new Random();
            string szam = "+36";
            for (int i = 0; i < 8; i++)
            {
                szam += rnd.Next(0, 10);
            }
            return szam;
        }
    }
}