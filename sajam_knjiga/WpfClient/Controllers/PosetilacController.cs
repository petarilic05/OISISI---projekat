using System.Collections.Generic;
using Core.DAO;
using Core.Models;
using Core.Observer;

namespace WpfClient.Controllers
{
    //Veza izmedju prozora (View) i podataka (Model) za posetioce
    public class PosetilacController
    {
        private PosetilacDao _posetilacDao;

        public PosetilacController(PosetilacDao posetilacDao)
        {
            _posetilacDao = posetilacDao;
        }

        public List<Posetilac> GetAll()
        {
            return _posetilacDao.GetAll();
        }

        //Vraca false ako vec postoji posetilac sa tim brojem karte
        public bool Add(Posetilac posetilac)
        {
            return _posetilacDao.Add(posetilac);
        }

        //Menja samo osnovne podatke posetioca
        public bool Update(Posetilac posetilac)
        {
            return _posetilacDao.Update(posetilac);
        }

        //Prozor se prijavljuje da bude obavesten kad se posetioci promene
        public void Subscribe(IObserver observer)
        {
            _posetilacDao.PosetilacSubject.Subscribe(observer);
        }
    }
}