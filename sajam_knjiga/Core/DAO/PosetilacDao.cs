using System.Collections.Generic;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.DAO
{
    public class PosetilacDao
    {
        private const string ImeFajla = "posetioci.csv";
        private List<Posetilac> _posetioci = new List<Posetilac>();

        //Posmatraci (prozori) se prijavljuju ovde da bi znali kad se posetioci promene
        public Subject PosetilacSubject = new Subject();

        //Pri pravljenju DAO-a ucitavamo posetioce iz fajla
        public PosetilacDao()
        {
            List<string[]> redovi = Serializer.Ucitaj(ImeFajla);
            foreach (string[] red in redovi)
            {
                Posetilac posetilac = new Posetilac();
                posetilac.FromCSV(red);
                _posetioci.Add(posetilac);
            }
        }

        public List<Posetilac> GetAll()
        {
            return _posetioci;
        }

        //Trazimo posetioca po broju clanske karte
        public Posetilac? GetByBrojKarte(string brojKarte)
        {
            foreach (Posetilac posetilac in _posetioci)
            {
                if (posetilac.BrojClanskeKarte == brojKarte)
                {
                    return posetilac;
                }
            }
            return null;
        }

        //Dodaje posetioca samo ako broj clanske karte jos ne postoji.
        //Vraca true ako je dodat, false ako vec postoji posetilac sa tom kartom.
        public bool Add(Posetilac posetilac)
        {
            if (GetByBrojKarte(posetilac.BrojClanskeKarte) != null)
            {
                return false;
            }

            _posetioci.Add(posetilac);
            Save();
            PosetilacSubject.NotifyObservers();
            return true;
        }

        //Menja samo osnovne podatke posetioca.
        //Kupovine, lista zelja i prosecna ocena ostaju kakve su bile,
        //a broj clanske karte se ne menja jer je to kljuc posetioca.
        //Vraca false ako posetilac sa tim brojem karte ne postoji.
        public bool Update(Posetilac izmenjen)
        {
            Posetilac? postojeci = GetByBrojKarte(izmenjen.BrojClanskeKarte);
            if (postojeci == null)
            {
                return false;
            }

            postojeci.Ime = izmenjen.Ime;
            postojeci.Prezime = izmenjen.Prezime;
            postojeci.DatumRodjenja = izmenjen.DatumRodjenja;
            postojeci.Adresa = izmenjen.Adresa;
            postojeci.Telefon = izmenjen.Telefon;
            postojeci.Email = izmenjen.Email;
            postojeci.GodinaClanstva = izmenjen.GodinaClanstva;
            postojeci.Status = izmenjen.Status;

            Save();
            PosetilacSubject.NotifyObservers();
            return true;
        }

        public void Delete(string brojKarte)
        {
            Posetilac? zaBrisanje = GetByBrojKarte(brojKarte);
            if (zaBrisanje != null)
            {
                _posetioci.Remove(zaBrisanje);
                Save();
                PosetilacSubject.NotifyObservers();
            }
        }

        //Pretvaramo sve posetioce u redove teksta i upisujemo ih u fajl
        public void Save()
        {
            List<string[]> redovi = new List<string[]>();
            foreach (Posetilac posetilac in _posetioci)
            {
                redovi.Add(posetilac.ToCSV());
            }
            Serializer.Snimi(ImeFajla, redovi);
        }
    }
}