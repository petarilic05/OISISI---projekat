using System.Collections.Generic;
using Core.Models;
using Core.Observer;
using Core.Utils;

namespace Core.DAO
{
    // Po uzoru na VehiclesDAO (Vezbe 3, CRUDExample)
    public class KupovinaDao
    {
        private const string ImeFajla = "kupovine.csv";
        private List<Kupovina> _kupovine = new List<Kupovina>();

        //Posmatraci (prozori) se prijavljuju ovde da bi znali kad se kupovine promene
        public Subject KupovinaSubject = new Subject();

        //Pri pravljenju DAO-a ucitavamo kupovine iz fajla
        public KupovinaDao()
        {
            List<string[]> redovi = Serializer.Ucitaj(ImeFajla);
            foreach (string[] red in redovi)
            {
                Kupovina kupovina = new Kupovina();
                kupovina.FromCSV(red);
                _kupovine.Add(kupovina);
            }
        }

        public List<Kupovina> GetAll()
        {
            return _kupovine;
        }

        //Trazimo kupovinu po Id-ju
        public Kupovina? GetById(int id)
        {
            foreach (Kupovina kupovina in _kupovine)
            {
                if (kupovina.Id == id)
                {
                    return kupovina;
                }
            }
            return null;
        }

        //Id se dodeljuje automatski, pa duplikat nije moguc
        public void Add(Kupovina kupovina)
        {
            //Novi Id = najveci postojeci Id + 1
            int najveciId = 0;
            foreach (Kupovina k in _kupovine)
            {
                if (k.Id > najveciId)
                {
                    najveciId = k.Id;
                }
            }
            kupovina.Id = najveciId + 1;

            _kupovine.Add(kupovina);
            Save();
            KupovinaSubject.NotifyObservers();
        }

        //Menja samo datum, ocenu i komentar.
        //Posetilac i knjiga se ne menjaju jer bi se pokidale veze sa njima.
        //Vraca false ako kupovina sa tim Id-jem ne postoji.
        public bool Update(Kupovina izmenjena)
        {
            Kupovina? postojeca = GetById(izmenjena.Id);
            if (postojeca == null)
            {
                return false;
            }

            postojeca.DatumKupovine = izmenjena.DatumKupovine;
            postojeca.Ocena = izmenjena.Ocena;
            postojeca.Komentar = izmenjena.Komentar;

            Save();
            KupovinaSubject.NotifyObservers();
            return true;
        }

        public void Delete(int id)
        {
            Kupovina? zaBrisanje = GetById(id);
            if (zaBrisanje != null)
            {
                _kupovine.Remove(zaBrisanje);
                Save();
                KupovinaSubject.NotifyObservers();
            }
        }

        //Pretvaramo sve kupovine u redove teksta i upisujemo ih u fajl
        public void Save()
        {
            List<string[]> redovi = new List<string[]>();
            foreach (Kupovina kupovina in _kupovine)
            {
                redovi.Add(kupovina.ToCSV());
            }
            Serializer.Snimi(ImeFajla, redovi);
        }
    }
}