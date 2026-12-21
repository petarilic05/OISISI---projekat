using System;
using System.Windows;
using System.Windows.Controls;
using WpfClient.DTO;

namespace WpfClient.Views
{
    //Dijalog za dodavanje i izmenu autora
    public partial class AutorDialog : Window
    {
        //Podaci koje je korisnik uneo (vraca se glavnom prozoru)
        public AutorDTO NoviAutor { get; private set; } = new AutorDTO();

        //Autor koji se menja (za dodavanje je null)
        private AutorDTO? _izmena = null;

        //Konstruktor za dodavanje autora
        public AutorDialog()
        {
            InitializeComponent();
        }

        //Konstruktor za izmenu autora (popunjava formu podacima postojeceg autora)
        public AutorDialog(AutorDTO autor) : this()
        {
            _izmena = autor;
            Title = "Izmena autora";

            ImeTextBox.Text = autor.Ime;
            PrezimeTextBox.Text = autor.Prezime;
            DatumPicker.SelectedDate = autor.DatumRodjenja;
            UlicaTextBox.Text = autor.Ulica;
            BrojTextBox.Text = autor.Broj;
            GradTextBox.Text = autor.Grad;
            DrzavaTextBox.Text = autor.Drzava;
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
            //Poziva se i dok se forma pravi, pa dugme mozda jos ne postoji
            if (PotvrdiDugme == null)
            {
                return;
            }

            bool validno = true;

            //Obavezna polja ne smeju biti prazna
            if (ImeTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (PrezimeTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (UlicaTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (BrojTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (GradTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (DrzavaTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (TelefonTextBox.Text.Trim() == "")
            {
                validno = false;
            }
            if (BrojLkTextBox.Text.Trim() == "")
            {
                validno = false;
            }

            //Email mora sadrzati znak @
            if (!EmailTextBox.Text.Contains("@"))
            {
                validno = false;
            }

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
            //Pravimo DTO od onoga sto je korisnik upisao
            AutorDTO autor = new AutorDTO();
            autor.Ime = ImeTextBox.Text.Trim();
            autor.Prezime = PrezimeTextBox.Text.Trim();

            //Dugme Potvrdi je aktivno samo kad je datum izabran, pa ovde datum sigurno postoji
            DateTime datum = DateTime.Today;
            if (DatumPicker.SelectedDate != null)
            {
                datum = DatumPicker.SelectedDate.Value;
            }
            autor.DatumRodjenja = datum;

            autor.Ulica = UlicaTextBox.Text.Trim();
            autor.Broj = BrojTextBox.Text.Trim();
            autor.Grad = GradTextBox.Text.Trim();
            autor.Drzava = DrzavaTextBox.Text.Trim();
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