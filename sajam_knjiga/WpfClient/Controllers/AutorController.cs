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

        public AutorController(AutorDao autorDao, KnjigaDao knjigaDao)
        {
            _autorDao = autorDao;
            _autorService = new AutorService(autorDao, knjigaDao);
        }

        public List<Autor> GetAll()
        {
            return _autorDao.GetAll();
        }

        public void Add(Autor autor)
        {
            _autorDao.Add(autor);
        }

        public void Update(Autor autor)
        {
            _autorDao.Update(autor);
        }

        //Autor se ne sme obrisati ako je jedini autor neke knjige
        public bool MozeDaSeObrise(int autorId)
        {
            return _autorService.MozeDaSeObrise(autorId);
        }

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