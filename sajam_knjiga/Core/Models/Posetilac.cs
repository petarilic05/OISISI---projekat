using System;
using System.Collections.Generic;
using System.Globalization;
using Core.Interfaces;
using Core.Utils;

namespace Core.Models
{
    // Model posetioca (#posetilac)
    public class Posetilac : ISerijalizacija
    {
        public string BrojClanskeKarte { get; set; } = "";
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public DateTime DatumRodjenja { get; set; }
        public Adresa Adresa { get; set; } = new Adresa();
        public string Telefon { get; set; } = "";
        public string Email { get; set; } = "";
        public int GodinaClanstva { get; set; }
        public StatusPosetioca Status { get; set; }
        public double ProsecnaOcena { get; set; }

        // Veze sa drugim entitetima cuvamo preko njihovih kljuceva
        public List<int> KupovineIds { get; set; } = new List<int>();
        public List<string> ListaZeljaIsbn { get; set; } = new List<string>();

        public Posetilac() { }

        public string[] ToCSV()
        {
            List<string> kupovineKaoTekst = new List<string>();
            foreach (int id in KupovineIds)
            {
                kupovineKaoTekst.Add(id.ToString());
            }

            string status = "R";
            if (Status == StatusPosetioca.VIP)
            {
                status = "V";
            }
            string[] vrednosti = new string[15];
            vrednosti[0] = BrojClanskeKarte;
            vrednosti[1] = Ime;
            vrednosti[2] = Prezime;
            vrednosti[3] = DatumRodjenja.ToString("yyyy-MM-dd");
            vrednosti[4] = Adresa.Ulica;
            vrednosti[5] = Adresa.Broj;
            vrednosti[6] = Adresa.Grad;
            vrednosti[7] = Adresa.Drzava;
            vrednosti[8] = Telefon;
            vrednosti[9] = Email;
            vrednosti[10] = GodinaClanstva.ToString();
            vrednosti[11] = status;
            vrednosti[12] = ProsecnaOcena.ToString(CultureInfo.InvariantCulture);
            vrednosti[13] = Serializer.ListaUTekst(kupovineKaoTekst);
            vrednosti[14] = Serializer.ListaUTekst(ListaZeljaIsbn);
            return vrednosti;
        }

        public void FromCSV(string[] values)
        {
            BrojClanskeKarte = values[0];
            Ime = values[1];
            Prezime = values[2];
            DatumRodjenja = DateTime.ParseExact(values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Adresa = new Adresa(values[4], values[5], values[6], values[7]);
            Telefon = values[8];
            Email = values[9];
            GodinaClanstva = int.Parse(values[10]);

            if (values[11] == "V")
            {
                Status = StatusPosetioca.VIP;
            }
            else
            {
                Status = StatusPosetioca.Redovan;
            }

            ProsecnaOcena = double.Parse(values[12], CultureInfo.InvariantCulture);

            KupovineIds = new List<int>();
            List<string> kupovineKaoTekst = Serializer.TekstULIstu(values[13]);
            foreach (string tekst in kupovineKaoTekst)
            {
                KupovineIds.Add(int.Parse(tekst));
            }

            ListaZeljaIsbn = Serializer.TekstULIstu(values[14]);
        }


        public override string ToString()
        {
            return BrojClanskeKarte + " " + Ime + " " + Prezime;
        }
    }
}
    