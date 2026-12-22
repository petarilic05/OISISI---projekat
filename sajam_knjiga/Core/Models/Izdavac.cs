using System.Collections.Generic;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models
{
    // Model izdavaca (#izdavac)
    public class Izdavac : ISerijalizacija
    {
        public string Sifra { get; set; } = "";
        public string Naziv { get; set; } = "";

        // Id autora koji je sef (0 znaci da sef jos nije postavljen)
        public int SefId { get; set; }

        public List<int> AutoriIds { get; set; } = new List<int>();
        public List<string> KnjigeIsbn { get; set; } = new List<string>();

        public Izdavac() { }

        // Pretvaranje izdavaca u niz tekstualnih podataka (jedan red u fajlu)
        public string[] ToCSV()
        {
            List<string> autoriKaoTekst = new List<string>();
            foreach (int id in AutoriIds)
            {
                autoriKaoTekst.Add(id.ToString());
            }

            string[] vrednosti = new string[5];
            vrednosti[0] = Sifra;
            vrednosti[1] = Naziv;
            vrednosti[2] = SefId.ToString();
            vrednosti[3] = Serializer.ListaUTekst(autoriKaoTekst);
            vrednosti[4] = Serializer.ListaUTekst(KnjigeIsbn);
            return vrednosti;
        }

        // Suprotno od ToCSV(): od niza tekstova popunjavamo izdavaca
        public void FromCSV(string[] values)
        {
            Sifra = values[0];
            Naziv = values[1];
            SefId = int.Parse(values[2]);

            AutoriIds = new List<int>();
            List<string> autoriKaoTekst = Serializer.TekstULIstu(values[3]);
            foreach (string tekst in autoriKaoTekst)
            {
                AutoriIds.Add(int.Parse(tekst));
            }

            KnjigeIsbn = Serializer.TekstULIstu(values[4]);
        }

        public override string ToString()
        {
            return Sifra + " " + Naziv;
        }
    }
}
