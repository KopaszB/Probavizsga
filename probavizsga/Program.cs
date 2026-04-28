using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NetworkHelper;

namespace probavizsga
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Telefon> telefonok = Backend.GET("http://localhost:3000/telefonok").Send().As<List<Telefon>>();

            Console.WriteLine("1. feladat: Kompakt okostelefonok:");
            telefonok.Where(x => x.kijelzo_merete < 6 && x.okostelefon == 1).ToList().ForEach(w => Console.WriteLine($"\t- {w.modell} ({w.kijelzo_merete})"));

            Console.WriteLine("\n2. feladat: Keresés:");
            Console.Write("Add meg a telefon nevében, vagy leírásában keresemdő szót: ");
            string keresendo = Console.ReadLine().ToLower().Trim();
            var talalat = telefonok.Where(x => x.modell.ToLower().Contains(keresendo) || x.leiras.ToLower().Contains(keresendo)).ToList();
            if (talalat.Count()==0)
            {
                Console.WriteLine("\tNincs találat.");
            }
            else
            {
                Console.WriteLine($"\t{talalat.Count()} találat van:\n");
                foreach (var item in talalat)
                {
                    Console.WriteLine($"\tTelefon neve: {item.modell} ({(item.okostelefon==1?"Okos telefon":"Buta telefon")})");
                    Console.WriteLine($"\tLeírás: {item.leiras.Substring(0,70)}...\n\t------------------------");
                }
            }

            Console.WriteLine("\n3. feladat: Kijelzőméretenként hány telefon van:");
            telefonok.GroupBy(x => x.kijelzo_merete).Select(y => new { meret = y.Key, db = y.Count() }).OrderBy(z => z.meret).ToList().ForEach(w => Console.WriteLine($"\t{w.meret} col: {w.db} db"));

            Console.ReadKey();
        }
    }
}
