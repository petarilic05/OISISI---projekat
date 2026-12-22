using System;
using System.Collections.Generic;
using System.ComponentModel;
using Core.Models;

namespace WpfClient.DTO
{
    //Podaci posetioca za prikaz u prozoru (prozor ne radi direktno sa modelom Posetilac)
    public class PosetilacDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        //Podaci koji se ne menjaju u formi, samo se prenose
        public double ProsecnaOcena { get; set; }
        public List<int> KupovineIds { get; set; } = new List<int>();
        public List<string> ListaZeljaIsbn { get; set; } = new List<string>();

        private string brojClanskeKarte = "";
        public string BrojClanskeKarte
        {
            get { return brojClanskeKarte; }
            set { brojClanskeKarte = value; OnPropertyChanged("BrojClanskeKarte"); }
        }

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

        private int godinaClanstva;
        public int GodinaClanstva
        {
            get { return godinaClanstva; }
            set { godinaClanstva = value; OnPropertyChanged("GodinaClanstva"); }
        }

        private StatusPosetioca status;
        public StatusPosetioca Status
        {
            get { return status; }
            set { status = value; OnPropertyChanged("Status"); }
        }

        //Adresa kao jedan tekst, za kolonu "Adresa" u tabeli
        public string AdresaTekst
        {
            get { return Ulica + " " + Broj + ", " + Grad + ", " + Drzava; }
        }

        //Prazan DTO (za dodavanje novog posetioca)
        public PosetilacDTO()
        {
        }

        //DTO napravljen od postojeceg posetioca
        public PosetilacDTO(Posetilac posetilac)
        {
            BrojClanskeKarte = posetilac.BrojClanskeKarte;
            Ime = posetilac.Ime;
            Prezime = posetilac.Prezime;
            DatumRodjenja = posetilac.DatumRodjenja;
            Ulica = posetilac.Adresa.Ulica;
            Broj = posetilac.Adresa.Broj;
            Grad = posetilac.Adresa.Grad;
            Drzava = posetilac.Adresa.Drzava;
            Telefon = posetilac.Telefon;
            Email = posetilac.Email;
            GodinaClanstva = posetilac.GodinaClanstva;
            Status = posetilac.Status;
            ProsecnaOcena = posetilac.ProsecnaOcena;
            KupovineIds = new List<int>(posetilac.KupovineIds);
            ListaZeljaIsbn = new List<string>(posetilac.ListaZeljaIsbn);
        }

        //Pretvaranje DTO-a nazad u model
        public Posetilac ToPosetilac()
        {
            Posetilac posetilac = new Posetilac();
            posetilac.BrojClanskeKarte = BrojClanskeKarte;
            posetilac.Ime = Ime;
            posetilac.Prezime = Prezime;
            posetilac.DatumRodjenja = DatumRodjenja;
            posetilac.Adresa = new Adresa(Ulica, Broj, Grad, Drzava);
            posetilac.Telefon = Telefon;
            posetilac.Email = Email;
            posetilac.GodinaClanstva = GodinaClanstva;
            posetilac.Status = Status;
            posetilac.ProsecnaOcena = ProsecnaOcena;
            posetilac.KupovineIds = new List<int>(KupovineIds);
            posetilac.ListaZeljaIsbn = new List<string>(ListaZeljaIsbn);
            return posetilac;
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}