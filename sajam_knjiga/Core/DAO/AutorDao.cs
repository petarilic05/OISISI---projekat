using System.Collections.Generic;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.DAO
{
    //Pristup podacima o autorima: drzi listu u memoriji i upisuje je u autori.csv
    public class AutorDao
    {
        private const string ImeFajla = "autori.csv";

        //Radna kopija spiska autora u memoriji
        private List<Autor> _autori = new List<Autor>();

        //Posmatraci (prozori) se prijavljuju ovde da bi znali kad se autori promene
        public Subject AutorSubject = new Subject();

        //Pri pravljenju DAO-a ucitavamo autore iz fajla
        public AutorDao()
        {
            List<string[]> redovi = Serializer.Ucitaj(ImeFajla);
            foreach (string[] red in redovi)
            {
                Autor autor = new Autor();
                autor.FromCSV(red);
                _autori.Add(autor);
            }
        }

        //Vraca sve autore
        public List<Autor> GetAll()
        {
            return _autori;
        }

        //Trazimo autora po Id-ju.
        public Autor? GetById(int id)
        {
            foreach (Autor autor in _autori)
            {
                if (autor.Id == id)
                {
                    return autor;
                }
            }
            return null;
        }

        //Dodaje autora, upisuje fajl i obavestava posmatrace
        public void Add(Autor autor)
        {
            //Novi Id = najveci postojeci Id + 1
            int najveciId = 0;
            foreach (Autor a in _autori)
            {
                if (a.Id > najveciId)
                {
                    najveciId = a.Id;
                }
            }
            autor.Id = najveciId + 1;

            _autori.Add(autor);
            Save();
            AutorSubject.NotifyObservers();
        }

        //Zamenjujemo postojeceg autora izmenjenim
        public void Update(Autor autor)
        {
            for (int i = 0; i < _autori.Count; i++)
            {
                if (_autori[i].Id == autor.Id)
                {
                    _autori[i] = autor;
                    Save();
                    AutorSubject.NotifyObservers();
                    return;
                }
            }
        }

        //Brise autora iz liste i iz fajla
        public void Delete(int id)
        {
            Autor? zaBrisanje = GetById(id);
            if (zaBrisanje != null)
            {
                _autori.Remove(zaBrisanje);
                Save();
                AutorSubject.NotifyObservers();
            }
        }

        //Pretvaramo sve autore u redove teksta i upisujemo ih u fajl
        public void Save()
        {
            List<string[]> redovi = new List<string[]>();
            foreach (Autor autor in _autori)
            {
                redovi.Add(autor.ToCSV());
            }
            Serializer.Snimi(ImeFajla, redovi);
        }
    }
}