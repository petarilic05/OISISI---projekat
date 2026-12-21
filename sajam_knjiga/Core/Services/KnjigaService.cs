using Core.DAO;
using Core.Models;

namespace Core.Services
{
    //Poslovna logika za knjige
    public class KnjigaService
    {
        private AutorDao _autorDao;
        private KnjigaDao _knjigaDao;

        //Servis koristi oba DAO-a, jer brisanje dira i autore i knjige
        public KnjigaService(AutorDao autorDao, KnjigaDao knjigaDao)
        {
            _autorDao = autorDao;
            _knjigaDao = knjigaDao;
        }

        //Brise knjigu i uklanja je iz liste knjiga svih autora
        public void ObrisiKnjigu(string isbn)
        {
            //Izbacujemo ISBN iz liste knjiga svih autora
            foreach (Autor autor in _autorDao.GetAll())
            {
                if (autor.KnjigeIsbn.Contains(isbn))
                {
                    autor.KnjigeIsbn.Remove(isbn);
                }
            }
            //Snimamo izmenjene autore, pa brisemo knjigu
            _autorDao.Save();

            _knjigaDao.Delete(isbn);
        }
    }
}