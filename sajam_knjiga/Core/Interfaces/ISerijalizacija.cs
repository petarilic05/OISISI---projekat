namespace Core.Interfaces
{
    //Ugovor: klasa koja se cuva u fajl mora znati da se pretvori u red teksta i nazad
    public interface ISerijalizacija
    {
        //Objekat u niz tekstova (jedan red u fajlu)
        string[] ToCSV();
        //Niz tekstova (jedan red iz fajla) u objekat
        void FromCSV(string[] values);
    }
}