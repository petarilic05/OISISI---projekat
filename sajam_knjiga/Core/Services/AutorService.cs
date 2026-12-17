using Core.DAO;
using Core.Models;
using System;

namespace Core.Services
{
    //Poslovna logika za autore
    public class AutorService
    {
        private AutorDao _autorDao;
        private KnjigaDao _knjigaDao;

        public AutorService(AutorDao autorDao, KnjigaDao knjigaDao)
        {
            _autorDao = autorDao;
            _knjigaDao = knjigaDao;
        }

        //Autor se ne sme obrisati ako je jedini autor neke knjige
        public bool MozeDaSeObrise(int autorId)
        {
            foreach (Knjiga knjiga in _knjigaDao.GetAll())
            {
                if (knjiga.AutoriIds.Contains(autorId) && knjiga.AutoriIds.Count == 1)
                {
                    return false;
                }
            }
            return true;
        }

        //Brisanje autora i uklanjanje sa svih knjiga na kojima je naveden
        public void ObrisiAutora(int autorId)
        {
            foreach (Knjiga knjiga in _knjigaDao.GetAll())
            {
                if (knjiga.AutoriIds.Contains(autorId))
                {
                    knjiga.AutoriIds.Remove(autorId);
                }
            }
            _knjigaDao.Save();

            _autorDao.Delete(autorId);
        }

        // Pretraga autora (nije osetljiva na velicinu slova)
        public List<Autor> Pretrazi(string upit)
        {
            upit = upit.Trim();

            //Prazan upit: vracamo sve autore (kopiju liste, da original ostane isti)
            if (upit == "")
            {
                return new List<Autor>(_autorDao.GetAll());
            }

            string[] reci = upit.Split(',');
            for (int i = 0; i < reci.Length; i++)
            {
                reci[i] = reci[i].Trim().ToLower();
            }

            List<Autor> rezultat = new List<Autor>();

            //Dozvoljene su jedna ili dve reci, a prva je obavezna
            if (reci.Length > 2 || reci[0] == "")
            {
                return rezultat;
            }

            foreach (Autor autor in _autorDao.GetAll())
            {
                bool poklapa = autor.Prezime.ToLower().Contains(reci[0]);

                if (reci.Length == 2 && !autor.Ime.ToLower().Contains(reci[1]))
                {
                    poklapa = false;
                }

                if (poklapa)
                {
                    rezultat.Add(autor);
                }
            }
            return rezultat;
        }


        //Sortiranje autora po izabranoj koloni
        public void Sortiraj(List<Autor> lista, string kolona, bool rastuce)
        {
            Comparison<Autor>? poredjenje = kolona switch
            {
                "Ime" => (a, b) => Uporedi(a.Ime, b.Ime),
                "Prezime" => (a, b) => Uporedi(a.Prezime, b.Prezime),
                "Email" => (a, b) => Uporedi(a.Email, b.Email),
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

        //Poredjenje tekstualnih vrednosti bez obzira na velika i mala slova
        private int Uporedi(string? prvi, string? drugi)
        {
            return StringComparer.CurrentCultureIgnoreCase.Compare(prvi, drugi);
        }

    }
}