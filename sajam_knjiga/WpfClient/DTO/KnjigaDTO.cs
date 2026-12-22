
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace WpfClient.DTO
{
    //Podaci knjige za prikaz u prozoru (isto kao AutorDTO)
    public class KnjigaDTO : INotifyPropertyChanged
    {
        private string _isbn = string.Empty;
        private string _naziv = string.Empty;
        private string _zanr = string.Empty;
        private int _godinaIzdanja;
        private decimal _cena;
        private int _brojStrana;
        private List<int> _autoriIds = new List<int>();
        private string _izdavacSifra = string.Empty;
        private List<string> _kupciBrojeviKartica = new List<string>();
        private List<string> _listaZeljaBrojeviKartica = new List<string>();

        //Prazan DTO
        public KnjigaDTO()
        {
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        public string Isbn
        {
            get { return _isbn; }
            set { _isbn = value; OnPropertyChanged(); }
        }

        public string Naziv
        {
            get { return _naziv; }
            set { _naziv = value; OnPropertyChanged(); }
        }

        public string Zanr
        {
            get { return _zanr; }
            set { _zanr = value; OnPropertyChanged(); }
        }

        public int GodinaIzdanja
        {
            get { return _godinaIzdanja; }
            set { _godinaIzdanja = value; OnPropertyChanged(); }
        }

        public decimal Cena
        {
            get { return _cena; }
            set { _cena = value; OnPropertyChanged(); }
        }

        public int BrojStrana
        {
            get { return _brojStrana; }
            set { _brojStrana = value; OnPropertyChanged(); }
        }

        public List<int> AutoriIds
        {
            get { return _autoriIds; }
            set { _autoriIds = value; OnPropertyChanged(); }
        }

        public string IzdavacSifra
        {
            get { return _izdavacSifra; }
            set { _izdavacSifra = value; OnPropertyChanged(); }
        }

        public List<string> KupciBrojeviKartica
        {
            get { return _kupciBrojeviKartica; }
            set { _kupciBrojeviKartica = value; OnPropertyChanged(); }
        }

        public List<string> ListaZeljaBrojeviKartica
        {
            get { return _listaZeljaBrojeviKartica; }
            set { _listaZeljaBrojeviKartica = value; OnPropertyChanged(); }
        }

        //DTO napravljen od postojece knjige
        public KnjigaDTO(Knjiga knjiga)
        {
            Isbn = knjiga.Isbn;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Cena = knjiga.Cena;
            BrojStrana = knjiga.BrojStrana;
            AutoriIds = new List<int>(knjiga.AutoriIds);
            IzdavacSifra = knjiga.IzdavacSifra;
            KupciBrojeviKartica = new List<string>(knjiga.KupciBrojeviKartica);
            ListaZeljaBrojeviKartica = new List<string>(knjiga.ListaZeljaBrojeviKartica);
        }

        //Pretvaranje DTO-a nazad u model
        public Knjiga ToKnjiga()
        {
            return new Knjiga
            {
                Isbn = Isbn,
                Naziv = Naziv,
                Zanr = Zanr,
                GodinaIzdanja = GodinaIzdanja,
                Cena = Cena,
                BrojStrana = BrojStrana,
                AutoriIds = new List<int>(AutoriIds),
                IzdavacSifra = IzdavacSifra,
                KupciBrojeviKartica = new List<string>(KupciBrojeviKartica),
                ListaZeljaBrojeviKartica = new List<string>(ListaZeljaBrojeviKartica)
            };
        }

        //Javlja prozoru da se svojstvo promenilo
        private void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
