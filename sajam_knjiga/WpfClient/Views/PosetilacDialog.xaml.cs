using System;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using WpfClient.DTO;

namespace WpfClient.Views
{
    public partial class PosetilacDialog : Window
    {
        public PosetilacDTO NoviPosetilac { get; private set; } = new PosetilacDTO();

        public PosetilacDialog()
        {
            InitializeComponent();
        }

        private void Polje_Promenjeno(object sender, TextChangedEventArgs e)
        {
            ProveriFormu();
        }

        private void Datum_Promenjen(object? sender, SelectionChangedEventArgs e)
        {
            ProveriFormu();
        }

        private void Status_Promenjen(object sender, SelectionChangedEventArgs e)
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

            if (BrojKarteTextBox.Text.Trim() == "" || ImeTextBox.Text.Trim() == "" ||
                PrezimeTextBox.Text.Trim() == "" || UlicaTextBox.Text.Trim() == "" ||
                BrojTextBox.Text.Trim() == "" || GradTextBox.Text.Trim() == "" ||
                DrzavaTextBox.Text.Trim() == "" || TelefonTextBox.Text.Trim() == "")
            {
                validno = false;
            }

            if (!EmailTextBox.Text.Contains("@"))
            {
                validno = false;
            }

            if (DatumPicker.SelectedDate == null || DatumPicker.SelectedDate.Value > DateTime.Today)
            {
                validno = false;
            }

            int godina;
            if (!int.TryParse(GodinaTextBox.Text, out godina) || godina < 1)
            {
                validno = false;
            }

            if (StatusComboBox.SelectedIndex == -1)
            {
                validno = false;
            }

            PotvrdiDugme.IsEnabled = validno;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            PosetilacDTO posetilac = new PosetilacDTO();
            posetilac.BrojClanskeKarte = BrojKarteTextBox.Text.Trim();
            posetilac.Ime = ImeTextBox.Text.Trim();
            posetilac.Prezime = PrezimeTextBox.Text.Trim();
            posetilac.DatumRodjenja = DatumPicker.SelectedDate ?? DateTime.Today;
            posetilac.Ulica = UlicaTextBox.Text.Trim();
            posetilac.Broj = BrojTextBox.Text.Trim();
            posetilac.Grad = GradTextBox.Text.Trim();
            posetilac.Drzava = DrzavaTextBox.Text.Trim();
            posetilac.Telefon = TelefonTextBox.Text.Trim();
            posetilac.Email = EmailTextBox.Text.Trim();
            posetilac.GodinaClanstva = int.Parse(GodinaTextBox.Text);

            if (StatusComboBox.SelectedIndex == 1)
            {
                posetilac.Status = StatusPosetioca.VIP;
            }
            else
            {
                posetilac.Status = StatusPosetioca.Redovan;
            }

            NoviPosetilac = posetilac;
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}