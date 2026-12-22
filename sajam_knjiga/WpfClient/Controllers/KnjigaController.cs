using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers
{
    //Veza izmedju prozora (View) i podataka (Model) za knjige
    public class KnjigaController
    {
        private KnjigaDao _knjigaDao;
        private KnjigaService _knjigaService;

        public KnjigaController(AutorDao autorDao, KnjigaDao knjigaDao)
        {
            _knjigaDao = knjigaDao;
            _knjigaService = new KnjigaService(autorDao, knjigaDao);
        }

        //Vraca sve knjige
        public List<Knjiga> GetAll()
        {
            return _knjigaDao.GetAll();
        }
        public bool Add(Knjiga knjiga)
        {
            if (_knjigaDao.GetByIsbn(knjiga.Isbn) != null)
            {
                return false;
            }
            _knjigaDao.Add(knjiga);
            return true;
        }
        public void Update(Knjiga knjiga)
        {
            _knjigaDao.Update(knjiga);
        }

        //Brisanje ide preko servisa, jer treba urediti i autore
        public void Delete(string isbn)
        {
            _knjigaService.ObrisiKnjigu(isbn);
        }

        //Prozor se prijavljuje da bude obavesten kad se knjige promene
        public void Subscribe(IObserver observer)
        {
            _knjigaDao.KnjigaSubject.Subscribe(observer);
        }
    }
}