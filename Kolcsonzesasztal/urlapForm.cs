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

namespace Kolcsonzesasztal
{
    public partial class urlapForm : Form
    {
        public urlapForm()
        {
            InitializeComponent();
        }
        private void urlapForm_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        private void buttonhozza_Click(object sender, EventArgs e)
        {
            string filename = "kolcsonzesek.csv";
            int maxId = 0;

            if (!File.Exists(filename))
            {
                using (StreamWriter sw = new StreamWriter(filename, false, Encoding.UTF8))
                {
                    sw.WriteLine("\"kolcsonzes_szama\";\"ugyfel\";\"rendszam\";\"automarka\";\"automodell\";\"napi_dij\";\"mettol\";\"meddig\"");
                }
            }

            using (StreamReader sr = new StreamReader(filename, Encoding.UTF8))
            {
                string sor;

                // fejléc átugrása
                sr.ReadLine();

                while ((sor = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(sor)) continue;

                    string[] parts = sor.Split(';')
                                        .Select(x => x.Trim().Trim('"'))
                                        .ToArray();

                    if (parts.Length < 1) continue;

                    if (int.TryParse(parts[0], out int id))
                    {
                        if (id > maxId)
                            maxId = id;
                    }
                }
            }

            int ujid = maxId + 1;

            if (!int.TryParse(textBoxnapi.Text, out int napiDij))
            {
                MessageBox.Show("Hibás napi díj!");
                return;
            }

            if (!DateTime.TryParse(textBoxkezdete.Text, out DateTime kezdet))
            {
                MessageBox.Show("Hibás kezdési dátum!");
                return;
            }

            if (!DateTime.TryParse(textBoxvege.Text, out DateTime vege))
            {
                MessageBox.Show("Hibás befejezési dátum!");
                return;
            }

            if (vege < kezdet)
            {
                MessageBox.Show("A kölcsönzés vége nem lehet korábban, mint a kezdete!");
                return;
            }
            Kolcsonzes uj = new Kolcsonzes(
                ujid,
                textBoxugynev.Text,
                textBoxrend.Text,
                textBoxmarka.Text,
                textBoxmodell.Text,
                napiDij,
                kezdet,
                vege
            );

            string ujSor =
                $"\"{uj.Id}\";\"{Escape(uj.ugyfel)}\";\"{Escape(uj.rendszam)}\";\"{Escape(uj.automarka)}\";\"{Escape(uj.automodell)}\";\"{uj.napidij}\";\"{uj.kolcsonzeskezdete:yyyy-MM-dd}\";\"{uj.kolcsonzesvege:yyyy-MM-dd}\"";

            using (StreamWriter sw = new StreamWriter(filename, true, Encoding.UTF8))
            {
                sw.WriteLine(ujSor);
            }

            MessageBox.Show("Sikeres mentés!");
        }
        private string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\"", "\"\"");
        }

        private void buttonvissza_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
