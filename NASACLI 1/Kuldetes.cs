using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace NASACLI_1
{
    public class Kuldetes
    {
        public string Nev { get; private set; }
        public int Ev { get; private set; }
        public string Celpont { get; private set; }
        public int Legenyseg { get; private set; }
        public bool Sikeres { get; private set; }
        public string Leiras { get; private set; }
        public double Koltseg { get; private set; }
        public double HasznosTeher { get; private set; }

        public Kuldetes(string sor)
        {
            string[] adatok = sor.Split(";");

            Nev = adatok[0];
            Ev = int.Parse(adatok[1]);
            Celpont = adatok[2];
            Legenyseg = int.Parse(adatok[3]);
            Sikeres = adatok[4] == "Igen";
            Leiras = adatok[5];
            Koltseg = Convert.ToDouble(adatok[6]);
            HasznosTeher = Convert.ToDouble(adatok[7]);

        }
        public  string KockazatiSzint()
        {
            if (HasznosTeher >= 10000 && Koltseg >= 1)
            {
                return "Magas";
            }
            else if (HasznosTeher >= 10000 || Koltseg >= 1)
            {
                return "Közepes";
            }
            else return "Alacsony";
        }
    }
}
