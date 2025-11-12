using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Raktar
{
    public partial class MainWindow : Window
    {
        private string fajlNev = "raktar.txt";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void HozzaAd_Click(object sender, RoutedEventArgs e)
        {
            string nev = TermekNev.Text.Trim();
            string arSzoveg = EgysegAr.Text.Trim();
            string dbSzoveg = DarabSzam.Text.Trim();

            if (string.IsNullOrEmpty(nev) || string.IsNullOrEmpty(arSzoveg) || string.IsNullOrEmpty(dbSzoveg))
            {
                MessageBox.Show("Mindenhova kell valami", "Hiba");
                return;
            }

            if (!int.TryParse(arSzoveg, out int ar) || !int.TryParse(dbSzoveg, out int db) || ar <= 0 || db <= 0)
            {
                MessageBox.Show("Ár és Darabszám only Pozitív!!", "Hiba");
                return;
            }

            string sor = $"{nev}, {ar*db} Ft, {db} db";
            keszletLista.Items.Add(sor);

            TermekNev.Text = "";
            EgysegAr.Text = "";
            DarabSzam.Text = "";

            FrissitOsszesito();
        }

        private void Torles_Click(object sender, RoutedEventArgs e)
        {
            if (keszletLista.SelectedItem != null)
            {
                keszletLista.Items.Remove(keszletLista.SelectedItem);
                FrissitOsszesito();
            }
            else
            {
                MessageBox.Show("Mit kell törölni? jelölje ki", "Hiba");
            }
        }

        private void Mentes_Click(object sender, RoutedEventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(fajlNev))
            {
                foreach (var item in keszletLista.Items)
                {
                    sw.WriteLine(item.ToString());
                }
            }
            MessageBox.Show("Progress Saved");
        }

        private void Betoltes_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(fajlNev))
            {
                keszletLista.Items.Clear();
                foreach (var sor in File.ReadAllLines(fajlNev))
                {
                    keszletLista.Items.Add(sor);
                }
                FrissitOsszesito();
            }
            else
            {
                MessageBox.Show("A fájl nem található!", "Hiba");
            }
        }

        private void FrissitOsszesito()
        {
            int osszesDb = 0;

            foreach (var item in keszletLista.Items)
            {
                string sor = item.ToString();
                string[] reszek = sor.Split(',');
                if (reszek.Length == 3)
                {
                    string dbResz = reszek[2].Trim().Replace(" db", "");
                    if (int.TryParse(dbResz, out int db))
                    {
                        osszesDb += db;
                    }
                }
            }
            OsszesDarab.Content = $"{osszesDb} db";
        }
    }
}
