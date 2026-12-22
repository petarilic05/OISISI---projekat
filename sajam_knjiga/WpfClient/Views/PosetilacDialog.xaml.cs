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
        private PosetilacDTO? _izmena = null;

        public PosetilacDialog()
        {
            InitializeComponent();
            KupljeneTab.Visibility = Visibility.Collapsed;
            ZeljeTab.Visibility = Visibility.Collapsed;
        }

        public PosetilacDialog(PosetilacDTO posetilac) : this()
        {
            _izmena = posetilac;
            Title = "Izmena posetioca";
            KupljeneTab.Visibility = Visibility.Visible;
            ZeljeTab.Visibility = Visibility.Visible;

            BrojKarteTextBox.Text = posetilac.BrojClanskeKarte;
            BrojKarteTextBox.IsReadOnly = true;
            ImeTextBox.Text = posetilac.Ime;
            PrezimeTextBox.Text = posetilac.Prezime;
            DatumPicker.SelectedDate = posetilac.DatumRodjenja;
            UlicaTextBox.Text = posetilac.Ulica;
            BrojTextBox.Text = posetilac.Broj;
            GradTextBox.Text = posetilac.Grad;
            DrzavaTextBox.Text = posetilac.Drzava;
            TelefonTextBox.Text = posetilac.Telefon;
            EmailTextBox.Text = posetilac.Email;
            GodinaTextBox.Text = posetilac.GodinaClanstva.ToString();

            if (posetilac.Status == StatusPosetioca.VIP)
            {
                StatusComboBox.SelectedIndex = 1;
            }
            else
            {
                StatusComboBox.SelectedIndex = 0;
            }

            ProveriFormu();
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

            if (_izmena != null)
            {
                posetilac.ProsecnaOcena = _izmena.ProsecnaOcena;
                posetilac.KupovineIds = _izmena.KupovineIds;
                posetilac.ListaZeljaIsbn = _izmena.ListaZeljaIsbn;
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