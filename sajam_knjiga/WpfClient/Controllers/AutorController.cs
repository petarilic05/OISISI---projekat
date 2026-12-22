using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers
{
    //Veza izmedju prozora (View) i podataka (Model) za autore
    public class AutorController
    {
        private AutorDao _autorDao;
        private AutorService _autorService;

        //Kontroler pravi servis, kojem trebaju oba DAO-a
        public AutorController(AutorDao autorDao, KnjigaDao knjigaDao)
        {
            _autorDao = autorDao;
            _autorService = new AutorService(autorDao, knjigaDao);
        }

        //Vraca sve autore (prozor ih pretvara u DTO)
        public List<Autor> GetAll()
        {
            return _autorDao.GetAll();
        }

        //Prosledjuje novog autora DAO-u
        public void Add(Autor autor)
        {
            _autorDao.Add(autor);
        }

        //Prosledjuje izmenjenog autora DAO-u
        public void Update(Autor autor)
        {
            _autorDao.Update(autor);
        }

        //Autor se ne sme obrisati ako je jedini autor neke knjige
        public bool MozeDaSeObrise(int autorId)
        {
            return _autorService.MozeDaSeObrise(autorId);
        }

        //Brisanje ide preko servisa, jer treba urediti i knjige
        public void Delete(int autorId)
        {
            _autorService.ObrisiAutora(autorId);
        }

        //Prozor se prijavljuje da bude obavesten kad se autori promene
        public void Subscribe(IObserver observer)
        {
            _autorDao.AutorSubject.Subscribe(observer);
        }
    }
}