using Core.DAO;
using Core.Models;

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
    }
}