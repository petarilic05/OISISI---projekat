using System;
using System.Collections.Generic;
using System.IO;

namespace Core.Utils
{
    //Pomocna klasa: cita i pise redove teksta u fajlove.
    //Jedan red u fajlu = jedan objekat. Kolone su razdvojene znakom '|'.
    public static class Serializer
    {
        //Pravimo punu putanju do fajla u folderu "Data".
        //Koristimo Path.DirectorySeparatorChar, kako trazi specifikacija.
        private static string NapraviPutanju(string imeFajla)
        {
            string folder = AppContext.BaseDirectory + "Data";
            return folder + Path.DirectorySeparatorChar + imeFajla;
        }

        //Citamo fajl i vracamo listu redova. Svaki red je niz kolona.
        public static List<string[]> Ucitaj(string imeFajla)
        {
            List<string[]> redovi = new List<string[]>();
            string putanja = NapraviPutanju(imeFajla);

            //Ako fajl ne postoji vracamo praznu listu
            if (!File.Exists(putanja))
            {
                return redovi;
            }

            string[] linije = File.ReadAllLines(putanja);
            foreach (string linija in linije)
            {
                if (linija.Trim() != "")
                {
                    string[] kolone = linija.Split('|');
                    redovi.Add(kolone);
                }
            }
            return redovi;
        }

        //Upisujemo listu redova u fajl, stari sadrzaj se brise.
        public static void Snimi(string imeFajla, List<string[]> redovi)
        {
            string putanja = NapraviPutanju(imeFajla);

            //Ako folder "Data" ne postoji, napravi ga
            Directory.CreateDirectory(AppContext.BaseDirectory + "Data");

            List<string> linije = new List<string>();
            foreach (string[] kolone in redovi)
            {
                //Znak '|' u tekstu bi pokvario fajl, pa ga menjamo razmakom
                for (int i = 0; i < kolone.Length; i++)
                {
                    kolone[i] = kolone[i].Replace("|", " ");
                }
                linije.Add(string.Join("|", kolone));
            }
            File.WriteAllLines(putanja, linije);
        }

        //Spajamo listu tekstova u jedan tekst: ["a","b"] -> "a;b"
        public static string ListaUTekst(List<string> lista)
        {
            return string.Join(";", lista);
        }

        //Razdvajamo tekst u listu: "a;b" -> ["a","b"]. Prazan tekst daje praznu listu.
        public static List<string> TekstULIstu(string tekst)
        {
            List<string> lista = new List<string>();
            if (tekst.Trim() == "")
            {
                return lista;
            }

            string[] delovi = tekst.Split(';');
            foreach (string deo in delovi)
            {
                lista.Add(deo);
            }
            return lista;
        }
    }
}