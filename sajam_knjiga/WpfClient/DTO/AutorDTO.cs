using System;
using System.Collections.Generic;
using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO
{
    //Podaci autora za prikaz u prozoru (prozor ne radi direktno sa modelom Autor)
    public class AutorDTO : INotifyPropertyChanged
    {
        //Obavestava prozor kad se neko svojstvo promeni
        public event PropertyChangedEventHandler? PropertyChanged;

        public int Id { get; set; }
        public List<string> KnjigeIsbn { get; set; } = new List<string>();

        private string ime = "";
        public string Ime
        {
            get { return ime; }
            set { ime = value; OnPropertyChanged("Ime"); }
        }

        private string prezime = "";
        public string Prezime
        {
            get { return prezime; }
            set { prezime = value; OnPropertyChanged("Prezime"); }
        }

        private DateTime datumRodjenja = DateTime.Today;
        public DateTime DatumRodjenja
        {
            get { return datumRodjenja; }
            set { datumRodjenja = value; OnPropertyChanged("DatumRodjenja"); }
        }

        private string ulica = "";
        public string Ulica
        {
            get { return ulica; }
            set { ulica = value; OnPropertyChanged("Ulica"); }
        }

        private string broj = "";
        public string Broj
        {
            get { return broj; }
            set { broj = value; OnPropertyChanged("Broj"); }
        }

        private string grad = "";
        public string Grad
        {
            get { return grad; }
            set { grad = value; OnPropertyChanged("Grad"); }
        }

        private string drzava = "";
        public string Drzava
        {
            get { return drzava; }
            set { drzava = value; OnPropertyChanged("Drzava"); }
        }

        private string telefon = "";
        public string Telefon
        {
            get { return telefon; }
            set { telefon = value; OnPropertyChanged("Telefon"); }
        }

        private string email = "";
        public string Email
        {
            get { return email; }
            set { email = value; OnPropertyChanged("Email"); }
        }

        private string brojLicneKarte = "";
        public string BrojLicneKarte
        {
            get { return brojLicneKarte; }
            set { brojLicneKarte = value; OnPropertyChanged("BrojLicneKarte"); }
        }

        private int godineIskustva;
        public int GodineIskustva
        {
            get { return godineIskustva; }
            set { godineIskustva = value; OnPropertyChanged("GodineIskustva"); }
        }

        //Prazan DTO (za dodavanje novog autora)
        public AutorDTO()
        {
        }

        //DTO napravljen od postojeceg autora
        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            DatumRodjenja = autor.DatumRodjenja;
            Ulica = autor.Adresa.Ulica;
            Broj = autor.Adresa.Broj;
            Grad = autor.Adresa.Grad;
            Drzava = autor.Adresa.Drzava;
            Telefon = autor.Telefon;
            Email = autor.Email;
            BrojLicneKarte = autor.BrojLicneKarte;
            GodineIskustva = autor.GodineIskustva;
            KnjigeIsbn = new List<string>(autor.KnjigeIsbn);
        }

        //Pretvaranje DTO-a nazad u model
        public Autor ToAutor()
        {
            Autor autor = new Autor();
            autor.Id = Id;
            autor.Ime = Ime;
            autor.Prezime = Prezime;
            autor.DatumRodjenja = DatumRodjenja;
            autor.Adresa = new Adresa(Ulica, Broj, Grad, Drzava);
            autor.Telefon = Telefon;
            autor.Email = Email;
            autor.BrojLicneKarte = BrojLicneKarte;
            autor.GodineIskustva = GodineIskustva;
            autor.KnjigeIsbn = new List<string>(KnjigeIsbn);
            return autor;
        }

        //Javlja prozoru da se svojstvo promenilo
        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}