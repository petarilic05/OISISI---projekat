using System.Collections.Generic;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.DAO
{
    public class KnjigaDao
    {
        private const string ImeFajla = "knjige.csv";
        private List<Knjiga> _knjige = new List<Knjiga>();

        //Posmatraci (prozori) se prijavljuju ovde da bi znali kad se knjige promene
        public Subject KnjigaSubject = new Subject();

        //Pri pravljenju DAO-a ucitavamo knjige iz fajla
        public KnjigaDao()
        {
            List<string[]> redovi = Serializer.Ucitaj(ImeFajla);
            foreach (string[] red in redovi)
            {
                Knjiga knjiga = new Knjiga();
                knjiga.FromCSV(red);
                _knjige.Add(knjiga);
            }
        }

        //Vraca sve knjige
        public List<Knjiga> GetAll()
        {
            return _knjige;
        }

        //Trazimo knjigu po ISBN-u
        public Knjiga? GetByIsbn(string isbn)
        {
            foreach (Knjiga knjiga in _knjige)
            {
                if (knjiga.Isbn == isbn)
                {
                    return knjiga;
                }
            }
            return null;
        }

        //Dodaje knjigu, upisuje fajl i obavestava posmatrace 
        public void Add(Knjiga knjiga)
        {
            _knjige.Add(knjiga);
            Save();
            KnjigaSubject.NotifyObservers();
        }

        //Zamenjujemo postojecu knjigu izmenjenom
        public void Update(Knjiga knjiga)
        {
            for (int i = 0; i < _knjige.Count; i++)
            {
                if (_knjige[i].Isbn == knjiga.Isbn)
                {
                    _knjige[i] = knjiga;
                    Save();
                    KnjigaSubject.NotifyObservers();
                    return;
                }
            }
        }

        //Brise knjigu iz liste i iz fajla
        public void Delete(string isbn)
        {
            Knjiga? zaBrisanje = GetByIsbn(isbn);
            if (zaBrisanje != null)
            {
                _knjige.Remove(zaBrisanje);
                Save();
                KnjigaSubject.NotifyObservers();
            }
        }

        //Pretvaramo sve knjige u redove teksta i upisujemo ih u fajl
        public void Save()
        {
            List<string[]> redovi = new List<string[]>();
            foreach (Knjiga knjiga in _knjige)
            {
                redovi.Add(knjiga.ToCSV());
            }
            Serializer.Snimi(ImeFajla, redovi);
        }
    }
}