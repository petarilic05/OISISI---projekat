using System.Collections.Generic;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.DAO
{
    public class IzdavacDao
    {
        private const string ImeFajla = "izdavaci.csv";
        private List<Izdavac> _izdavaci = new List<Izdavac>();

        //Posmatraci (prozori) se prijavljuju ovde da bi znali kad se izdavaci promene
        public Subject IzdavacSubject = new Subject();

        //Pri pravljenju DAO-a ucitavamo izdavace iz fajla
        public IzdavacDao()
        {
            List<string[]> redovi = Serializer.Ucitaj(ImeFajla);
            foreach (string[] red in redovi)
            {
                Izdavac izdavac = new Izdavac();
                izdavac.FromCSV(red);
                _izdavaci.Add(izdavac);
            }
        }

        public List<Izdavac> GetAll()
        {
            return _izdavaci;
        }

        //Trazimo izdavaca po sifri
        public Izdavac? GetBySifra(string sifra)
        {
            foreach (Izdavac izdavac in _izdavaci)
            {
                if (izdavac.Sifra == sifra)
                {
                    return izdavac;
                }
            }
            return null;
        }

        //Dodaje izdavaca samo ako sifra jos ne postoji.
        //Vraca true ako je dodat, false ako vec postoji izdavac sa tom sifrom.
        public bool Add(Izdavac izdavac)
        {
            if (GetBySifra(izdavac.Sifra) != null)
            {
                return false;
            }

            _izdavaci.Add(izdavac);
            Save();
            IzdavacSubject.NotifyObservers();
            return true;
        }

        //Menja samo naziv izdavaca.
        //Sef, autori i knjige ostaju kakvi su bili, a sifra se ne menja jer je to kljuc.
        //Vraca false ako izdavac sa tom sifrom ne postoji.
        public bool Update(Izdavac izmenjen)
        {
            Izdavac? postojeci = GetBySifra(izmenjen.Sifra);
            if (postojeci == null)
            {
                return false;
            }

            postojeci.Naziv = izmenjen.Naziv;

            Save();
            IzdavacSubject.NotifyObservers();
            return true;
        }

        public void Delete(string sifra)
        {
            Izdavac? zaBrisanje = GetBySifra(sifra);
            if (zaBrisanje != null)
            {
                _izdavaci.Remove(zaBrisanje);
                Save();
                IzdavacSubject.NotifyObservers();
            }
        }

        //Pretvaramo sve izdavace u redove teksta i upisujemo ih u fajl
        public void Save()
        {
            List<string[]> redovi = new List<string[]>();
            foreach (Izdavac izdavac in _izdavaci)
            {
                redovi.Add(izdavac.ToCSV());
            }
            Serializer.Snimi(ImeFajla, redovi);
        }
    }
}