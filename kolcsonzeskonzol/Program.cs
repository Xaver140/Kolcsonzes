using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace kolcsonzeskonzol
{
    internal class Program
    {
        static List<Kolcsonzes> kolcsonzesek = new List<Kolcsonzes>();
        static void Main(string[] args)
        {
            Beolvas();

            //2.
            Console.WriteLine("2. Kölcsönzések száma: " + kolcsonzesek.Count);
            //3.
            Console.WriteLine("3. Legdrágább kölcsönzés: " + kolcsonzesek.OrderByDescending(k => k.napidij * (k.kolcsonzesvege - k.kolcsonzeskezdete).Days).First().ugyfel);
            //4.
            Console.WriteLine("4. Legnépszerűbb autómárka: " + kolcsonzesek.GroupBy(k => k.automarka).OrderByDescending(g => g.Count()).First().Key);
            //5.
            Console.WriteLine("5. Legtöbb autót kölcsönző ügyfél: " + kolcsonzesek.GroupBy(k => k.ugyfel).OrderByDescending(g => g.Count()).First().Key
                + " - " + kolcsonzesek.GroupBy(k => k.ugyfel).OrderByDescending(g => g.Count()).First().Count() + " kölcsönzés");
            //6.
            Console.WriteLine("6. Kölcsönzések átlagos időtartama: " + kolcsonzesek.Average(k => (k.kolcsonzesvege - k.kolcsonzeskezdete).Days) + " nap");
            //7.
            Console.WriteLine("7. Kölcsönzések összesített díja: " + kolcsonzesek.Sum(k => k.napidij * (k.kolcsonzesvege - k.kolcsonzeskezdete).Days) + " Ft");
            //8.
            Console.WriteLine("8. 2025. év decemberében történt kölcsönzések:" + kolcsonzesek.Count(k => k.kolcsonzeskezdete.Month == 12 && k.kolcsonzeskezdete.Year == 2025));
            //9.
            Console.WriteLine("9. Kérem adja meg egy ügyfél nevét a listázáshoz:");
            string ugyfelNev = Console.ReadLine();
            var ugyfelKolcsonzesei = kolcsonzesek.Where(k => k.ugyfel.Equals(ugyfelNev, StringComparison.OrdinalIgnoreCase)).ToList();
            if (ugyfelKolcsonzesei.Count > 0)
            {
                Console.WriteLine("Kölcsönzések az ügyfél számára: " + ugyfelNev);
                foreach (var kolcsonzes in ugyfelKolcsonzesei)
                {
                    int idotartam = (kolcsonzes.kolcsonzesvege - kolcsonzes.kolcsonzeskezdete).Days;
                    int fizetendoDij = idotartam * kolcsonzes.napidij;
                    Console.WriteLine($"Autó: {kolcsonzes.automarka} {kolcsonzes.automodell}, Időtartam: {idotartam} nap, Fizetendő díj: {fizetendoDij} Ft \n");
                }
            }
            else
            {
                Console.WriteLine("Nincs kölcsönzés az adott ügyfél számára: " + ugyfelNev);
            }
            //10.
            fajlbairas();
        }
        private static void Beolvas()
        {
            //1
            string filePath = "kolcsonzesek.csv";
            if (!File.Exists(filePath))
            {
                Console.WriteLine("A fájl nem található: " + filePath);
                return;
            }
            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    sr.ReadLine();
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] parts = line.Split(';')
                                             .Select(p => p.Trim('"'))
                                             .ToArray();


                        if (parts.Length == 8)
                        {
                            int id = int.Parse(parts[0]);
                            string ugyfel = parts[1];
                            string rendszam = parts[2];
                            string automarka = parts[3];
                            string automodell = parts[4];
                            int napidij = int.Parse(parts[5]);
                            DateTime kolcsonzeskezdete = DateTime.Parse(parts[6]);
                            DateTime kolcsonzesvege = DateTime.Parse(parts[7]);
                            Kolcsonzes kolcsonzes = new Kolcsonzes(id, ugyfel, rendszam, automarka, automodell, napidij, kolcsonzeskezdete, kolcsonzesvege);
                            kolcsonzesek.Add(kolcsonzes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a fájl beolvasása során: " + ex.Message);
            }
        }
        private static void fajlbairas()
        {
            //10.
            Console.WriteLine("10. Kérem adja meg egy ügyfél nevét a fájlba íráshoz:");
            string ugyfelNev = Console.ReadLine();
            using (StreamWriter sw = new StreamWriter(ugyfelNev))
            {
                sw.WriteLine("Id;Ugyfel;Rendszam;Automarka;Automodell;NapiDij;KolcsonzesKezdete;KolcsonzesVege");
                var ugyfelKolcsonzesei = kolcsonzesek.Where(k => k.ugyfel.Equals(ugyfelNev, StringComparison.OrdinalIgnoreCase)).ToList();
                foreach (var kolcsonzes in ugyfelKolcsonzesei)
                {
                    sw.WriteLine($"{kolcsonzes.Id};{kolcsonzes.ugyfel};{kolcsonzes.rendszam};{kolcsonzes.automarka};{kolcsonzes.automodell};{kolcsonzes.napidij};{kolcsonzes.kolcsonzeskezdete:yyyy-MM-dd};{kolcsonzes.kolcsonzesvege:yyyy-MM-dd}");
                }
            }
        }
    }
}
