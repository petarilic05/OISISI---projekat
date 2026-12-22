using System;
using System.Globalization;
using Core.Interfaces;

namespace Core.Models
{
    // Model kupovine (#kupovina)
    public class Kupovina : ISerijalizacija
    {
        public int Id { get; set; }
        public string BrojClanskeKarte { get; set; } = "";
        public string KnjigaIsbn { get; set; } = "";
        public DateTime DatumKupovine { get; set; }
        public int Ocena { get; set; }
        public string Komentar { get; set; } = "";

        public Kupovina() { }

        // Pretvaranje kupovine u niz tekstualnih podataka (jedan red u fajlu)
        public string[] ToCSV()
        {
            string[] vrednosti = new string[6];
            vrednosti[0] = Id.ToString();
            vrednosti[1] = BrojClanskeKarte;
            vrednosti[2] = KnjigaIsbn;
            vrednosti[3] = DatumKupovine.ToString("yyyy-MM-dd");
            vrednosti[4] = Ocena.ToString();
            vrednosti[5] = Komentar;
            return vrednosti;
        }

        // Suprotno od ToCSV(): od niza tekstova popunjavamo kupovinu
        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            BrojClanskeKarte = values[1];
            KnjigaIsbn = values[2];
            DatumKupovine = DateTime.ParseExact(values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Ocena = int.Parse(values[4]);
            Komentar = values[5];
        }

        public override string ToString()
        {
            return Id + " " + BrojClanskeKarte + " " + KnjigaIsbn;
        }
    }
}