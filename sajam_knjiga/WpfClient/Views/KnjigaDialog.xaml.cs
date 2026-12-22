using System;
using System.Windows;
using System.Windows.Controls;
using WpfClient.DTO;

namespace WpfClient.Views
{
    public partial class KnjigaDialog : Window
    {
        public KnjigaDTO NovaKnjiga { get; private set; } = new KnjigaDTO();
        private KnjigaDTO? _izmena = null;

        public KnjigaDialog()
        {
            InitializeComponent();
        }

        public KnjigaDialog(KnjigaDTO knjiga) : this()
        {
            _izmena = knjiga;
            Title = "Izmena knjige";

            IsbnTextBox.Text = knjiga.Isbn;
            IsbnTextBox.IsReadOnly = true;
            NazivTextBox.Text = knjiga.Naziv;
            ZanrTextBox.Text = knjiga.Zanr;
            GodinaTextBox.Text = knjiga.GodinaIzdanja.ToString();
            CenaTextBox.Text = knjiga.Cena.ToString();
            BrojStranaTextBox.Text = knjiga.BrojStrana.ToString();

            ProveriFormu();
        }

        private void Polje_Promenjeno(object sender, TextChangedEventArgs e)
        {
            ProveriFormu();
        }

        private void ProveriFormu()
        {
            if (PotvrdiDugme == null)
            {
                return;
            }

            bool validno = true;

            if (IsbnTextBox.Text.Trim() == "" || NazivTextBox.Text.Trim() == "" ||
                ZanrTextBox.Text.Trim() == "")
            {
                validno = false;
            }

            int godina;
            if (!int.TryParse(GodinaTextBox.Text, out godina) || godina < 1 || godina > DateTime.Today.Year)
            {
                validno = false;
            }

            decimal cena;
            if (!decimal.TryParse(CenaTextBox.Text, out cena) || cena <= 0)
            {
                validno = false;
            }

            int brojStrana;
            if (!int.TryParse(BrojStranaTextBox.Text, out brojStrana) || brojStrana <= 0)
            {
                validno = false;
            }

            PotvrdiDugme.IsEnabled = validno;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            KnjigaDTO knjiga = new KnjigaDTO();
            knjiga.Isbn = IsbnTextBox.Text.Trim();
            knjiga.Naziv = NazivTextBox.Text.Trim();
            knjiga.Zanr = ZanrTextBox.Text.Trim();
            knjiga.GodinaIzdanja = int.Parse(GodinaTextBox.Text);
            knjiga.Cena = decimal.Parse(CenaTextBox.Text);
            knjiga.BrojStrana = int.Parse(BrojStranaTextBox.Text);

            if (_izmena != null)
            {
                knjiga.AutoriIds = _izmena.AutoriIds;
                knjiga.IzdavacSifra = _izmena.IzdavacSifra;
                knjiga.KupciBrojeviKartica = _izmena.KupciBrojeviKartica;
                knjiga.ListaZeljaBrojeviKartica = _izmena.ListaZeljaBrojeviKartica;
            }

            NovaKnjiga = knjiga;
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}