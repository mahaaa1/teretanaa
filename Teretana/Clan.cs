using System;

namespace Teretana
{
    public class Clan
    {
        public string ImePrezime { get; set; }
        public string Telefon { get; set; }
        public string Vrsta { get; set; }
        public int Mjeseci { get; set; }
        public bool Sauna { get; set; }
        public bool Trener { get; set; }
        public decimal Cijena { get; set; }
        public DateTime Pocetak { get; set; }

        public DateTime Istek
        {
            get { return Pocetak.AddMonths(Mjeseci); }
        }

        public string Status(DateTime datum)
        {
            if (datum.Date < Pocetak) return "Još nije počela";
            if (datum.Date >= Istek) return "Istekla";
            return "Aktivna";
        }

        public override string ToString()
        {
            return ImePrezime + "   •   " + Vrsta + "   •   " + Istek.ToString("dd.MM.yyyy.");
        }
    }
}
