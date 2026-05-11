using System.IO;
using System.Windows;
using System.Windows.Controls;

using NASACLI_1;


namespace NasaWPF
{
    public partial class MainWindow : Window
    {
        List<Kuldetes> kuldetesek = new List<Kuldetes>();
        bool statisztikaMod = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Beolvas()
        {
            

            StreamReader sr = new StreamReader("NASAmissions.txt");
            sr.ReadLine();

            while (!sr.EndOfStream)
            {
                string sor = sr.ReadLine();
                Kuldetes k = new Kuldetes(sor);
                kuldetesek.Add(k);
            }

            sr.Close();
        }

        private void btnMindenAdat_Click(object sender, RoutedEventArgs e)
        {
            Beolvas();

            statisztikaMod = false;
            lblNev.Content = "Küldetések";

            dgKuldetesek.ItemsSource = null;
            dgKuldetesek.ItemsSource = kuldetesek;
        }

        private void dgKuldetesek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (statisztikaMod == false)
            {
                if (dgKuldetesek.SelectedItem is Kuldetes k)
                {
                    pbTeher.Value = k.HasznosTeher;
                    lblNev.Content = k.Nev;
                }
            }
            else
            {
                lblNev.Content = "Statisztika";
            }
        }

        private void btnStatisztika_Click(object sender, RoutedEventArgs e)
        {
            if (kuldetesek.Count == 0)
            {
                Beolvas();
            }

            statisztikaMod = true;
            lblNev.Content = "Statisztika";

            int emberes = kuldetesek.Count(x => x.Legenyseg > 0);
            int emberNelkuli = kuldetesek.Count(x => x.Legenyseg == 0);
            double atlagKoltseg = kuldetesek.Average(x => x.Koltseg);
            double atlagTeher = kuldetesek.Average(x => x.HasznosTeher);

            List<StatSor> statisztika = new List<StatSor>();

            statisztika.Add(new StatSor("Emberes küldetések száma", emberes.ToString()));
            statisztika.Add(new StatSor("Ember nélküli küldetések száma", emberNelkuli.ToString()));
            statisztika.Add(new StatSor("Átlag költség", $"{atlagKoltseg:F2} mrd USD"));
            statisztika.Add(new StatSor("Átlag hasznos teher", $"{atlagTeher:F2} kg"));

            dgKuldetesek.ItemsSource = null;
            dgKuldetesek.ItemsSource = statisztika;
        }
    }

    public class StatSor
    {
        public string Nev { get; set; }
        public string Ertek { get; set; }

        public StatSor(string nev, string ertek)
        {
            Nev = nev;
            Ertek = ertek;
        }
    }
}