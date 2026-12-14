using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Teretana
{
    public partial class Form1 : Form
    {
        // Mjesečne cijene u KM, po redoslijedu vrsta članarine.
        readonly string[] vrste = { "Studentska", "Standardna", "Premium" };
        readonly decimal[] cijene = { 30, 50, 70 };
        const decimal sauna = 10;
        const decimal trener = 40;
        readonly int[] trajanja = { 1, 3, 6, 12 };

        List<Clan> clanovi = new List<Clan>();
        readonly XmlSerializer format = new XmlSerializer(typeof(List<Clan>));
        readonly string putanja = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Teretana", "clanovi.xml");

        public Form1()
        {
            InitializeComponent();
            for (int i = 0; i < vrste.Length; i++)
                cmbVrsta.Items.Add(vrste[i] + " (" + cijene[i] + " KM mjesečno)");

            cmbTrajanje.Items.AddRange(new string[] { "1 mjesec", "3 mjeseca", "6 mjeseci", "12 mjeseci" });
            chkSauna.Text = "Sauna (+" + sauna + " KM mjesečno)";
            chkTrener.Text = "Personalni trener (+" + trener + " KM mjesečno)";
            cmbVrsta.SelectedIndex = 1;
            cmbTrajanje.SelectedIndex = 0;
            dtpPocetak.MaxDate = new DateTime(9997, 12, 31);

            cmbVrsta.SelectedIndexChanged += OsvjeziCijenu;
            cmbTrajanje.SelectedIndexChanged += OsvjeziCijenu;
            chkSauna.CheckedChanged += OsvjeziCijenu;
            chkTrener.CheckedChanged += OsvjeziCijenu;
            OsvjeziCijenu(this, EventArgs.Empty);
            UcitajClanove();
        }

        decimal IzracunajCijenu()
        {
            decimal mjesecno = cijene[cmbVrsta.SelectedIndex];
            if (chkSauna.Checked) mjesecno += sauna;
            if (chkTrener.Checked) mjesecno += trener;
            return mjesecno * trajanja[cmbTrajanje.SelectedIndex];
        }

        void OsvjeziCijenu(object sender, EventArgs e)
        {
            lblUkupno.Text = "Ukupno   " + IzracunajCijenu().ToString("0.00") + " KM";
        }

        private void btnDodaj_Dogadjaj(object sender, EventArgs e)
        {
            string ime = txtIme.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            if (!Regex.IsMatch(ime, @"^\p{L}[\p{L}'’.-]*(\s+\p{L}[\p{L}'’.-]*)+$"))
            {
                MessageBox.Show("Unesi ime i prezime člana.");
                txtIme.Focus();
                return;
            }
            if (!Regex.IsMatch(telefon, @"^\+?[0-9 ()/-]+$") ||
                !Regex.IsMatch(Regex.Replace(telefon, @"\D", ""), @"^\d{6,15}$"))
            {
                MessageBox.Show("Unesi ispravan telefon, npr. 061 123 456.");
                txtTelefon.Focus();
                return;
            }

            Clan novi = new Clan
            {
                ImePrezime = ime,
                Telefon = telefon,
                Vrsta = vrste[cmbVrsta.SelectedIndex],
                Mjeseci = trajanja[cmbTrajanje.SelectedIndex],
                Pocetak = dtpPocetak.Value.Date,
                Sauna = chkSauna.Checked,
                Trener = chkTrener.Checked,
                Cijena = IzracunajCijenu()
            };

            clanovi.Add(novi);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(putanja));
                string privremena = putanja + ".tmp";
                using (FileStream fajl = File.Create(privremena))
                    format.Serialize(fajl, clanovi);
                if (File.Exists(putanja)) File.Replace(privremena, putanja, null);
                else File.Move(privremena, putanja);
            }
            catch (Exception greska)
            {
                clanovi.Remove(novi);
                MessageBox.Show("Član nije sačuvan. " + greska.Message);
                return;
            }

            lstClanovi.Items.Add(novi);
            lstClanovi.SelectedItem = novi;
            txtIme.Clear();
            txtTelefon.Clear();
            chkSauna.Checked = chkTrener.Checked = false;
            dtpPocetak.Value = DateTime.Today;
            txtIme.Focus();
        }

        void UcitajClanove()
        {
            if (!File.Exists(putanja)) return;
            try
            {
                using (FileStream fajl = File.OpenRead(putanja))
                    clanovi = (List<Clan>)format.Deserialize(fajl);
                foreach (Clan clan in clanovi)
                    lstClanovi.Items.Add(clan);
                if (clanovi.Count > 0) lstClanovi.SelectedIndex = 0;
            }
            catch (Exception greska)
            {
                btnDodaj.Enabled = false;
                MessageBox.Show("Učitavanje nije uspjelo. Unos je zaustavljen radi zaštite podataka. " + greska.Message);
            }
        }

        private void lstClanovi_Dogadjaj(object sender, EventArgs e)
        {
            Clan c = lstClanovi.SelectedItem as Clan;
            if (c == null) return;
            lblDetalji.Text = c.ImePrezime + "  •  " + c.Telefon +
                "\n" + c.Vrsta + "  •  " + c.Mjeseci + " mj.  •  " + c.Cijena.ToString("0.00") + " KM" +
                "\nSauna " + (c.Sauna ? "DA" : "NE") + "     Personalni trener " + (c.Trener ? "DA" : "NE") +
                "\nPočetak   " + c.Pocetak.ToString("dd.MM.yyyy.") +
                "\nIstek         " + c.Istek.ToString("dd.MM.yyyy.") +
                "\nStatus      " + c.Status(DateTime.Today);
        }

        private void btnProvjeri_Dogadjaj(object sender, EventArgs e)
        {
            Clan c = lstClanovi.SelectedItem as Clan;
            if (c == null)
            {
                MessageBox.Show("Prvo odaberi člana iz liste.");
                return;
            }
            lstClanovi_Dogadjaj(sender, e);
            MessageBox.Show(c.Status(DateTime.Today) + "\nDatum isteka   " +
                c.Istek.ToString("dd.MM.yyyy."), c.ImePrezime);
        }
    }
}
