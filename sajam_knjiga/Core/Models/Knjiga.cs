using System.Collections.Generic;
using System.Globalization;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models
{
    // Model knjige (#knjiga)
    public class Knjiga : ISerijalizacija
    {
        public string Isbn { get; set; } = "";
        public string Naziv { get; set; } = "";
        public string Zanr { get; set; } = "";
        public int GodinaIzdanja { get; set; }
        public decimal Cena { get; set; }
        public int BrojStrana { get; set; }

        //Id-jevi autora ove knjige
        public List<int> AutoriIds { get; set; } = new List<int>();

        //Sifra izdavaca (Dusanov deo)
        public string IzdavacSifra { get; set; } = "";

        //Brojevi clanskih karata posetilaca koji su kupili knjigu
        public List<string> KupciBrojeviKartica { get; set; } = new List<string>();

        //Brojevi clanskih karata posetilaca koji je imaju na listi zelja
        public List<string> ListaZeljaBrojeviKartica { get; set; } = new List<string>();

        public Knjiga() { }

        //Pretvaranje knjige u niz tekstualnih podataka (jedan red u fajlu)
        public string[] ToCSV()
        {
            List<string> autoriKaoTekst = new List<string>();
            foreach (int id in AutoriIds)
            {
                autoriKaoTekst.Add(id.ToString());
            }

            string[] vrednosti = new string[10];
            vrednosti[0] = Isbn;
            vrednosti[1] = Naziv;
            vrednosti[2] = Zanr;
            vrednosti[3] = GodinaIzdanja.ToString();
            vrednosti[4] = Cena.ToString(CultureInfo.InvariantCulture);
            vrednosti[5] = BrojStrana.ToString();
            vrednosti[6] = Serializer.ListaUTekst(autoriKaoTekst);
            vrednosti[7] = IzdavacSifra;
            vrednosti[8] = Serializer.ListaUTekst(KupciBrojeviKartica);
            vrednosti[9] = Serializer.ListaUTekst(ListaZeljaBrojeviKartica);
            return vrednosti;
        }

        //Suprotno od ToCSV(): popunjava knjigu iz reda fajla
        public void FromCSV(string[] values)
        {
            Isbn = values[0];
            Naziv = values[1];
            Zanr = values[2];
            GodinaIzdanja = int.Parse(values[3]);
            Cena = decimal.Parse(values[4], CultureInfo.InvariantCulture);
            BrojStrana = int.Parse(values[5]);

  
            AutoriIds = new List<int>();
            List<string> autoriKaoTekst = Serializer.TekstULIstu(values[6]);
            foreach (string tekst in autoriKaoTekst)
            {
                AutoriIds.Add(int.Parse(tekst));
            }

            IzdavacSifra = values[7];
            KupciBrojeviKartica = Serializer.TekstULIstu(values[8]);
            ListaZeljaBrojeviKartica = Serializer.TekstULIstu(values[9]);
        }

        public override string ToString()
        {
            return Isbn + " " + Naziv;
        }
    }
}