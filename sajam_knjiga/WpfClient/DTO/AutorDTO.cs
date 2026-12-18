
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace Core.DTO
{
    public class AutorDTO : INotifyPropertyChanged
    {
        private int _id;
        private string _ime = string.Empty;
        private string _prezime = string.Empty;
        private DateTime _datumRodjenja;
        private Adresa _adresa = new Adresa();
        private string _telefon = string.Empty;
        private string _email = string.Empty;
        private string _brojLicneKarte = string.Empty;
        private int _godineIskustva;
        private List<string> _knjigeIsbn = new List<string>();

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Id
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(); }
        }

        public string Ime
        {
            get { return _ime; }
            set { _ime = value; OnPropertyChanged(); }
        }

        public string Prezime
        {
            get { return _prezime; }
            set { _prezime = value; OnPropertyChanged(); }
        }

        public DateTime DatumRodjenja
        {
            get { return _datumRodjenja; }
            set { _datumRodjenja = value; OnPropertyChanged(); }
        }

        public Adresa Adresa
        {
            get { return _adresa; }
            set { _adresa = value; OnPropertyChanged(); }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; OnPropertyChanged(); }
        }

        public string BrojLicneKarte
        {
            get { return _brojLicneKarte; }
            set { _brojLicneKarte = value; OnPropertyChanged(); }
        }

        public int GodineIskustva
        {
            get { return _godineIskustva; }
            set { _godineIskustva = value; OnPropertyChanged(); }
        }

        public List<string> KnjigeIsbn
        {
            get { return _knjigeIsbn; }
            set { _knjigeIsbn = value; OnPropertyChanged(); }
        }

        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            DatumRodjenja = autor.DatumRodjenja;
            Adresa = autor.Adresa;
            Telefon = autor.Telefon;
            Email = autor.Email;
            BrojLicneKarte = autor.BrojLicneKarte;
            GodineIskustva = autor.GodineIskustva;
            KnjigeIsbn = new List<string>(autor.KnjigeIsbn);
        }

        public Autor ToAutor()
        {
            return new Autor
            {
                Id = Id,
                Ime = Ime,
                Prezime = Prezime,
                DatumRodjenja = DatumRodjenja,
                Adresa = Adresa,
                Telefon = Telefon,
                Email = Email,
                BrojLicneKarte = BrojLicneKarte,
                GodineIskustva = GodineIskustva,
                KnjigeIsbn = new List<string>(KnjigeIsbn)
            };
        }

        private void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
