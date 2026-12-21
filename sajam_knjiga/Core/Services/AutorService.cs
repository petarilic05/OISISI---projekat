using Core.DAO;
using Core.Models;

namespace Core.Services
{
    //Poslovna logika za autore
    public class AutorService
    {
        private AutorDao _autorDao;
        private KnjigaDao _knjigaDao;

        //Servis koristi oba DAO-a, jer brisanje dira i autore i knjige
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

        //Brise autora i uklanja ga sa svih knjiga na kojima je naveden
        public void ObrisiAutora(int autorId)
        {
            //Izbacujemo Id autora iz svih knjiga 
            foreach (Knjiga knjiga in _knjigaDao.GetAll())
            {
                if (knjiga.AutoriIds.Contains(autorId))
                {
                    knjiga.AutoriIds.Remove(autorId);
                }
            }
            //Snimamo izmenjene knjige, pa brisemo autora  
            _knjigaDao.Save();

            _autorDao.Delete(autorId);
        }
    }
}