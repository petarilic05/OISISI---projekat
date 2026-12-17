using Core.DAO;
using Core.Models;
using System;

namespace Core.Services
{
    //Poslovna logika za knjige
    public class KnjigaService
    {
        private AutorDao _autorDao;
        private KnjigaDao _knjigaDao;

        public KnjigaService(AutorDao autorDao, KnjigaDao knjigaDao)
        {
            _autorDao = autorDao;
            _knjigaDao = knjigaDao;
        }

        //Brise knjigu i uklanja je iz liste knjiga svih autora
        public void ObrisiKnjigu(string isbn)
        {
            foreach (Autor autor in _autorDao.GetAll())
            {
                if (autor.KnjigeIsbn.Contains(isbn))
                {
                    autor.KnjigeIsbn.Remove(isbn);
                }
            }
            _autorDao.Save();

            _knjigaDao.Delete(isbn);
        }

        //Pretraga knjiga: deo naziva ili deo ISBN-a (nije osetljiva na velicinu slova)
        public List<Knjiga> Pretrazi(string upit)
        {
            upit = upit.Trim().ToLower();

            List<Knjiga> rezultat = new List<Knjiga>();
            foreach (Knjiga knjiga in _knjigaDao.GetAll())
            {
                if (upit == "" ||
                    knjiga.Naziv.ToLower().Contains(upit) ||
                    knjiga.Isbn.ToLower().Contains(upit))
                {
                    rezultat.Add(knjiga);
                }
            }
            return rezultat;
        }


        // Sortiranje knjiga po izabranoj koloni
        public void Sortiraj(List<Knjiga> lista, string kolona, bool rastuce)
        {
            Comparison<Knjiga>? poredjenje = kolona switch
            {
                "Isbn" => (a, b) => Uporedi(a.Isbn, b.Isbn),
                "Naziv" => (a, b) => Uporedi(a.Naziv, b.Naziv),
                "Cena" => (a, b) => a.Cena.CompareTo(b.Cena),
                "GodinaIzdanja" => (a, b) =>
                    a.GodinaIzdanja.CompareTo(b.GodinaIzdanja),
                "Zanr" => (a, b) => Uporedi(a.Zanr, b.Zanr),
                _ => null
            };

            if (poredjenje == null)
                return;

            lista.Sort((a, b) =>
            {
                int rezultat = poredjenje(a, b);
                return rastuce ? rezultat : -rezultat;
            });
        }

        // Poredjenje tekstualnih vrednosti bez obzira na velika i mala slova
        private int Uporedi(string? prvi, string? drugi)
        {
            return StringComparer.CurrentCultureIgnoreCase.Compare(prvi, drugi);
        }

    }
}