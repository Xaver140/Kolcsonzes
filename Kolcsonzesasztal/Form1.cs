using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace Kolcsonzesasztal
{
    public partial class MainForm : Form
    {
        static List<Kolcsonzes> kolcsonzesek = new List<Kolcsonzes>();
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //szűrés
            string nevszures = textBoxugynev.Text.ToLower();
            var szurt = kolcsonzesek.Where(k => k.ugyfel.ToLower().Contains(nevszures)).ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = szurt;

        }
        /*
            Menü létrehozása: Hozzon létre egy menüt, amely lehetővé teszi a különböző műveletek elérését (pl. kölcsönzések száma, legdrágább kölcsönzés, legnépszerűbb autómárka stb.).
            Kölcsönzések statisztikáinak megjelenítése: Hozzon létre egy külön szekciót, ahol megjelenítheti a kölcsönzések statisztikáit (pl. átlagos időtartam, összesített díj, 2025. decemberi kölcsönzések száma stb.).
         */

        private void fájlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filename = "kolcsonzesek.csv";
            kolcsonzesek.Clear();

            if (!File.Exists(filename))
            {
                MessageBox.Show("Nem találom a fájlt: " + filename);
                return;
            }
            using (StreamReader sr = new StreamReader(filename, Encoding.UTF8))
            {
                string line;

                sr.ReadLine();

                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';')
                                         .Select(x => x.Trim().Trim('"'))
                                         .ToArray();

                    if (parts.Length != 8)
                    {
                        continue;
                    }

                    if (!int.TryParse(parts[0], out int id)) continue;
                    string ugyfel = parts[1];
                    string rendszam = parts[2];
                    string automarka = parts[3];
                    string automodell = parts[4];
                    if (!int.TryParse(parts[5], out int napidij)) continue;

                    if (!DateTime.TryParseExact(parts[6], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime kolcsonzeskezdete))
                        continue;

                    if (!DateTime.TryParseExact(parts[7], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime kolcsonzesvege))
                        continue;

                    Kolcsonzes kolcsonzes = new Kolcsonzes(id, ugyfel, rendszam, automarka, automodell, napidij, kolcsonzeskezdete, kolcsonzesvege);
                    kolcsonzesek.Add(kolcsonzes);
                }
            }
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = kolcsonzesek;
        }

        private void hozzáadásToolStripMenuItem_Click(object sender, EventArgs e)
        {
            urlapForm urlap = new urlapForm();
            urlap.ShowDialog();
        }

        private void statisztikaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void kölcsönzésekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0)
            {
                MessageBox.Show("Nincs betöltött adat!");
                return;
            }

            MessageBox.Show($"Kölcsönzések száma: {kolcsonzesek.Count} db");
        }

        private void legdrágábbToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0)
            {
                MessageBox.Show("Nincs betöltött adat!");
                return;
            }

            var legdragabb = kolcsonzesek
                .Select(k => new
                {
                    Kolcsonzes = k,
                    Napok = Math.Max(1, (k.kolcsonzesvege - k.kolcsonzeskezdete).Days),
                    Osszeg = Math.Max(1, (k.kolcsonzesvege - k.kolcsonzeskezdete).Days) * k.napidij
                })
                .OrderByDescending(x => x.Osszeg)
                .First();

            var kx = legdragabb.Kolcsonzes;

            MessageBox.Show(
                $"Legdrágább kölcsönzés:\n\n" +
                $"Ügyfél: {kx.ugyfel}\n" +
                $"Autó: {kx.automarka} {kx.automodell}\n" +
                $"Időtartam: {legdragabb.Napok} nap\n" +
                $"Összesen: {legdragabb.Osszeg} Ft"
            );
        }

        private void legnépszerűbbMárkaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0)
            {
                MessageBox.Show("Nincs betöltött adat!");
                return;
            }

            var topMarka = kolcsonzesek
                .GroupBy(k => k.automarka)
                .Select(g => new { Marka = g.Key, Db = g.Count() })
                .OrderByDescending(x => x.Db)
                .First();

            MessageBox.Show(
                $"Legnépszerűbb autómárka:\n\n" +
                $"{topMarka.Marka}\n" +
                $"Előfordulás: {topMarka.Db} db"
            );
        }

        private void átlagIdőToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0)
            {
                MessageBox.Show("Nincs betöltött adat!");
                return;
            }

            double atlagNap = kolcsonzesek
                .Average(k => Math.Max(1,
                    (k.kolcsonzesvege - k.kolcsonzeskezdete).Days));

            MessageBox.Show($"Átlagos kölcsönzési idő: {atlagNap:F1} nap");
        }

        private void összesítettDíjToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0)
            {
                MessageBox.Show("Nincs betöltött adat!");
                return;
            }

            int osszesDij = kolcsonzesek
                .Sum(k =>
                    Math.Max(1,
                    (k.kolcsonzesvege - k.kolcsonzeskezdete).Days)
                    * k.napidij);

            MessageBox.Show($"Összesített díj: {osszesDij:N0} Ft");
        }

        private void decemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0)
            {
                MessageBox.Show("Nincs betöltött adat!");
                return;
            }

            int decemberDb = kolcsonzesek.Count(k =>
                k.kolcsonzeskezdete.Year == 2025 &&
                k.kolcsonzeskezdete.Month == 12);

            MessageBox.Show($"2025 decemberi kölcsönzések száma: {decemberDb} db");
        }
    }
}
