using System;
using System.Windows;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views
{
    public partial class AutorDialog : Window
    {
        //Autor koji je korisnik uneo 
        public Autor NoviAutor { get; private set; } = new Autor();

        //Autor koji se menja (za dodavanje je null)
        private Autor? _izmena = null;

        //Konstruktor za dodavanje autora
        public AutorDialog()
        {
            InitializeComponent();
        }

        //Konstruktor za izmenu autora (popunjava formu podacima postojeceg autora)
        public AutorDialog(Autor autor) : this()
        {
            _izmena = autor;
            Title = "Izmena autora";

            ImeTextBox.Text = autor.Ime;
            PrezimeTextBox.Text = autor.Prezime;
            DatumPicker.SelectedDate = autor.DatumRodjenja;
            UlicaTextBox.Text = autor.Adresa.Ulica;
            BrojTextBox.Text = autor.Adresa.Broj;
            GradTextBox.Text = autor.Adresa.Grad;
            DrzavaTextBox.Text = autor.Adresa.Drzava;
            TelefonTextBox.Text = autor.Telefon;
            EmailTextBox.Text = autor.Email;
            BrojLkTextBox.Text = autor.BrojLicneKarte;
            GodineTextBox.Text = autor.GodineIskustva.ToString();

            ProveriFormu();
        }

        //Poziva se pri svakoj promeni teksta u bilo kom polju
        private void Polje_Promenjeno(object sender, TextChangedEventArgs e)
        {
            ProveriFormu();
        }

        //Poziva se kad se izabere datum
        private void Datum_Promenjen(object? sender, SelectionChangedEventArgs e)
        {
            ProveriFormu();
        }

        //Dugme Potvrdi je aktivno samo ako je cela forma validno popunjena
        private void ProveriFormu()
        {
            if (PotvrdiDugme == null)
            {
                return;
            }

            bool validno = true;

            if (ImeTextBox.Text.Trim() == "") validno = false;
            if (PrezimeTextBox.Text.Trim() == "") validno = false;
            if (UlicaTextBox.Text.Trim() == "") validno = false;
            if (BrojTextBox.Text.Trim() == "") validno = false;
            if (GradTextBox.Text.Trim() == "") validno = false;
            if (DrzavaTextBox.Text.Trim() == "") validno = false;
            if (TelefonTextBox.Text.Trim() == "") validno = false;
            if (BrojLkTextBox.Text.Trim() == "") validno = false;

            //Email mora sadrzati znak @
            if (!EmailTextBox.Text.Contains("@")) validno = false;

            //Datum mora da bude izabran i ne sme biti u buducnosti
            if (DatumPicker.SelectedDate == null)
            {
                validno = false;
            }
            else if (DatumPicker.SelectedDate.Value > DateTime.Today)
            {
                validno = false;
            }

            //Godine iskustva moraju biti ceo broj (nula ili veci)
            int godine;
            if (!int.TryParse(GodineTextBox.Text, out godine) || godine < 0)
            {
                validno = false;
            }

            PotvrdiDugme.IsEnabled = validno;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            Autor autor = new Autor();
            autor.Ime = ImeTextBox.Text.Trim();
            autor.Prezime = PrezimeTextBox.Text.Trim();
            autor.DatumRodjenja = DatumPicker.SelectedDate!.Value;
            autor.Adresa = new Adresa(UlicaTextBox.Text.Trim(), BrojTextBox.Text.Trim(),
                                      GradTextBox.Text.Trim(), DrzavaTextBox.Text.Trim());
            autor.Telefon = TelefonTextBox.Text.Trim();
            autor.Email = EmailTextBox.Text.Trim();
            autor.BrojLicneKarte = BrojLkTextBox.Text.Trim();
            autor.GodineIskustva = int.Parse(GodineTextBox.Text);

            //Kod izmene zadrzavamo Id i spisak knjiga postojeceg autora
            if (_izmena != null)
            {
                autor.Id = _izmena.Id;
                autor.KnjigeIsbn = _izmena.KnjigeIsbn;
            }

            NoviAutor = autor;
            DialogResult = true;   //zatvara dijalog i javlja glavnom prozoru da je potvrdjeno
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;  //zatvara dijalog bez cuvanja
        }
    }
}