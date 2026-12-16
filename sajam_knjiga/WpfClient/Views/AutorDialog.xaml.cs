using System;
using System.Windows;
using System.Windows.Controls;
using Core.Models;

namespace WpfClient.Views
{
    public partial class AutorDialog : Window
    {
        // Autor koji je korisnik uneo (čita ga glavni prozor posle zatvaranja dijaloga)
        public Autor NoviAutor { get; private set; } = new Autor();

        public AutorDialog()
        {
            InitializeComponent();
        }

        // Poziva se pri svakoj promeni teksta u bilo kom polju
        private void Polje_Promenjeno(object sender, TextChangedEventArgs e)
        {
            ProveriFormu();
        }

        // Poziva se kad se izabere datum
        private void Datum_Promenjen(object? sender, SelectionChangedEventArgs e)
        {
            ProveriFormu();
        }

        // Dugme "Potvrdi" je aktivno samo ako je cela forma validno popunjena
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

            // E-mejl mora da sadrži znak @
            if (!EmailTextBox.Text.Contains("@")) validno = false;

            // Datum mora da bude izabran i ne sme biti u budućnosti
            if (DatumPicker.SelectedDate == null)
            {
                validno = false;
            }
            else if (DatumPicker.SelectedDate.Value > DateTime.Today)
            {
                validno = false;
            }

            // Godine iskustva moraju biti ceo broj, nula ili veći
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

            NoviAutor = autor;
            DialogResult = true;   // zatvara dijalog i javlja glavnom prozoru da je potvrđeno
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;  // zatvara dijalog bez čuvanja
        }
    }
}