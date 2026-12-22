using System.Collections.ObjectModel;
using System.Windows;
using System;
using System.Windows.Controls;
using System.Windows.Threading;
using Core.DAO;
using Core.Models;
using Core.Observer;
using WpfClient.Controllers;
using WpfClient.DTO;
using WpfClient.Views;

namespace WpfClient
{
    //Prozor je posmatrac (IObserver): kad se podaci promene, poziva se Update()
    public partial class MainWindow : Window, IObserver
    {
        private AutorController autorController;
        private KnjigaController knjigaController;
        private PosetilacController posetilacController;

        //Podaci koje prikazuju tabele
        private ObservableCollection<AutorDTO> autori = new ObservableCollection<AutorDTO>();
        private ObservableCollection<KnjigaDTO> knjige = new ObservableCollection<KnjigaDTO>();
        private ObservableCollection<PosetilacDTO> posetioci = new ObservableCollection<PosetilacDTO>();
        private DispatcherTimer sat = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();

            //Pravimo DAO objekte (ovde se ucitavaju CSV fajlovi) i kontrolere koji ih dele
            AutorDao autorDao = new AutorDao();
            KnjigaDao knjigaDao = new KnjigaDao();
            autorController = new AutorController(autorDao, knjigaDao);
            knjigaController = new KnjigaController(autorDao, knjigaDao);
            PosetilacDao posetilacDao = new PosetilacDao();
            posetilacController = new PosetilacController(posetilacDao);

            //Prozor zauzima 3/4 ekrana
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            //Tabele prikazuju ove dve liste  
            AutoriGrid.ItemsSource = autori;
            KnjigeGrid.ItemsSource = knjige;
            PosetiociGrid.ItemsSource = posetioci;

            //Prijavljujemo prozor kao posmatraca
            autorController.Subscribe(this);
            knjigaController.Subscribe(this);
            posetilacController.Subscribe(this);

            sat.Interval = TimeSpan.FromSeconds(1);
            sat.Tick += Sat_Tick;
            sat.Start();
            OsveziDatumVreme();

            Tabovi.SelectionChanged += Tabovi_SelectionChanged;
            Tabovi.SelectedIndex = 0;
            OsveziNazivTaba();

            Update();
        }

        //Poziva se automatski kad se promene autori ili knjige
        public void Update()
        {
            autori.Clear();
            foreach (Autor autor in autorController.GetAll())
            {
                autori.Add(new AutorDTO(autor));
            }

            knjige.Clear();
            foreach (Knjiga knjiga in knjigaController.GetAll())
            {
                knjige.Add(new KnjigaDTO(knjiga));
            }

            posetioci.Clear();
            foreach (Posetilac posetilac in posetilacController.GetAll())
            {
                posetioci.Add(new PosetilacDTO(posetilac));
            }
        }

        //Tab 0 = Posetioci, 1 = Autori, 2 = Knjige
        private void DodajDugme_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 0)
            {
                DodajPosetioca();
            }
            else if (Tabovi.SelectedIndex == 1)
            {
                DodajAutora();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                DodajKnjigu();
            }
            else
            {
                MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.");
            }
        }

        private void IzmeniDugme_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 0)
            {
                IzmeniPosetioca();
            }
            else if (Tabovi.SelectedIndex == 1)
            {
                IzmeniAutora();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                IzmeniKnjigu();
            }
            else
            {
                MessageBox.Show("Izmena za ovaj tab još nije implementirana.");
            }
        }

        private void ObrisiDugme_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 1)
            {
                ObrisiAutora();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                ObrisiKnjigu();
            }
            else
            {
                MessageBox.Show("Brisanje za ovaj tab još nije implementirano.");
            }
        }

        //Otvara dijalog i, ako je potvrdjen, salje novog autora kontroleru
        private void DodajAutora()
        {
            AutorDialog dijalog = new AutorDialog();
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                autorController.Add(dijalog.NoviAutor.ToAutor());
            }
        }

        private void DodajPosetioca()
        {
            PosetilacDialog dijalog = new PosetilacDialog();
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                bool uspeh = posetilacController.Add(dijalog.NoviPosetilac.ToPosetilac());
                if (!uspeh)
                {
                    MessageBox.Show("Posetilac sa ovim brojem članske karte već postoji.",
                                    "Dodavanje posetioca",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                }
            }
        }

        private void IzmeniPosetioca()
        {
            PosetilacDTO? izabran = PosetiociGrid.SelectedItem as PosetilacDTO;
            if (izabran == null)
            {
                MessageBox.Show("Izaberite posetioca u tabeli.", "Izmena posetioca");
                return;
            }

            PosetilacDialog dijalog = new PosetilacDialog(izabran);
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                posetilacController.Update(dijalog.NoviPosetilac.ToPosetilac());
            }
        }
        private void DodajKnjigu()
        {
            KnjigaDialog dijalog = new KnjigaDialog();
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                bool uspeh = knjigaController.Add(dijalog.NovaKnjiga.ToKnjiga());
                if (!uspeh)
                {
                    MessageBox.Show("Knjiga sa ovim ISBN-om već postoji.",
                                    "Dodavanje knjige",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                }
            }
        }
        private void IzmeniKnjigu()
        {
            KnjigaDTO? izabrana = KnjigeGrid.SelectedItem as KnjigaDTO;
            if (izabrana == null)
            {
                MessageBox.Show("Izaberite knjigu u tabeli.", "Izmena knjige");
                return;
            }

            KnjigaDialog dijalog = new KnjigaDialog(izabrana);
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                knjigaController.Update(dijalog.NovaKnjiga.ToKnjiga());
            }
        }
        private void IzmeniAutora()
        {
            AutorDTO? izabran = AutoriGrid.SelectedItem as AutorDTO;
            if (izabran == null)
            {
                MessageBox.Show("Izaberite autora u tabeli.", "Izmena autora");
                return;
            }

            AutorDialog dijalog = new AutorDialog(izabran);
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                autorController.Update(dijalog.NoviAutor.ToAutor());
            }
        }

        //Brise izabranog autora uz proveru zavisnosti i potvrdu
        private void ObrisiAutora()
        {
            AutorDTO? izabran = AutoriGrid.SelectedItem as AutorDTO;
            if (izabran == null)
            {
                MessageBox.Show("Izaberite autora u tabeli.", "Brisanje autora");
                return;
            }

            //Referencijalna zavisnost (autor ne sme biti jedini autor neke knjige)
            if (!autorController.MozeDaSeObrise(izabran.Id))
            {
                MessageBox.Show("Autor se ne može obrisati jer je jedini autor jedne ili više knjiga.",
                                "Brisanje autora");
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete autora?",
                "Brisanje autora",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (odgovor == MessageBoxResult.Yes)
            {
                autorController.Delete(izabran.Id);
            }
        }

        //Brise izabranu knjigu uz potvrdu
        private void ObrisiKnjigu()
        {
            KnjigaDTO? izabrana = KnjigeGrid.SelectedItem as KnjigaDTO;
            if (izabrana == null)
            {
                MessageBox.Show("Izaberite knjigu u tabeli.", "Brisanje knjige");
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete knjigu?",
                "Brisanje knjige",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (odgovor == MessageBoxResult.Yes)
            {
                knjigaController.Delete(izabrana.Isbn);
            }
        }

        private void Sat_Tick(object? sender, EventArgs e)
        {
            OsveziDatumVreme();
        }

        private void OsveziDatumVreme()
        {
            DatumVremeText.Text = DateTime.Now.ToString("dd.MM.yyyy.   HH:mm:ss");
        }

        private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OsveziNazivTaba();
        }

        private void OsveziNazivTaba()
        {
            TabItem? tab = Tabovi.SelectedItem as TabItem;
            if (tab != null)
            {
                TabStatusText.Text = "Tab: " + tab.Header;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Svi podaci su sačuvani.", "Save",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OtvoriPosetioce_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 0;
        }

        private void OtvoriAutore_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 1;
        }

        private void OtvoriKnjige_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 2;
        }

        private void OtvoriIzdavace_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Prozor za upravljanje izdavačima biće dodat u narednoj fazi.", "Izdavači");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            string tekst = "Sajam knjiga, verzija 1.0\n\n" +
                           "Desktop aplikacija za referenta sajma knjiga: evidencija posetilaca, autora, knjiga i izdavača.\n\n" +
                           "Autori:\n" +
                           "Dušan Soro - student 3. godine, FTN Novi Sad, smer Racunarstvo i Automatika\n" +
                           "Petar Ilic - student 3. godine, FTN Novi Sad, smer Racunarstvo i Automatika";
            MessageBox.Show(tekst, "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}