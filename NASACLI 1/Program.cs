
using System.Text;

namespace NASACLI_1
{
    public class Program
    {
        static List<Kuldetes> kuldetess = new List<Kuldetes>();
        static void Main(string[] args)
        {
            Beolvas();
            Feladat3();
            Feladat4();
            Feladat5();
        }

        public static void Feladat4()
        {
            bool megvan = false;

            while (megvan == false)
            {
                Console.WriteLine("Adja meg a misszió nevét!");
                string bekert = Console.ReadLine();

                for (int i = 0; i < kuldetess.Count; i++)
                {
                    if (kuldetess[i].Nev.ToLower().Contains(bekert.ToLower()))
                    {
                        megvan = true;
                        Console.WriteLine($"{kuldetess[i].Nev} {kuldetess[i].Ev} {kuldetess[i].Celpont} {(kuldetess[i].Sikeres ? "Sikeres" : "Sikertelen")}");
                    }
                }

                if (megvan == false)
                {
                    Console.WriteLine("Nincs ilyen misszió, próbáld újra!");
                }
            }
        }
        public static void Feladat5()
        {
            Console.WriteLine("Magas kockázatú küldetések:");

            for (int i = 0; i < kuldetess.Count; i++)
            {
                if (kuldetess[i].KockazatiSzint() == "Magas")
                {
                    Console.WriteLine($"{kuldetess[i].Nev}, {kuldetess[i].KockazatiSzint()}");
                }
            }
        }
        public static void Feladat3()
        {
            Console.WriteLine($"{kuldetess.Count()} kuldetes talalhato az allomanyba");
        }
        public void Feladat6()
        {
            double kicsi = kuldetess[0].HasznosTeher;
            for (int i = 0; i < kuldetess.Count; i++)
            {
                if (kuldetess[i].HasznosTeher<kicsi)
                {
                    kicsi = kuldetess[i].HasznosTeher;
                }
            }
            Console.WriteLine("kicsi:" + kicsi);
        }
        public static void Beolvas()
        {
            StreamReader sr = new StreamReader("NASAmissions.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string sor = sr.ReadLine();
                Kuldetes k = new Kuldetes(sor);
                kuldetess.Add(k);
            }

                    
                    
                   
            
        }
    }
}

