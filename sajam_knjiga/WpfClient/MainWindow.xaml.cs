using System.Collections.ObjectModel;
using System.Windows;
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

        //Podaci koje prikazuju tabele
        private ObservableCollection<AutorDTO> autori = new ObservableCollection<AutorDTO>();
        private ObservableCollection<KnjigaDTO> knjige = new ObservableCollection<KnjigaDTO>();

        public MainWindow()
        {
            InitializeComponent();

            //Pravimo DAO objekte (ovde se ucitavaju CSV fajlovi) i kontrolere koji ih dele
            AutorDao autorDao = new AutorDao();
            KnjigaDao knjigaDao = new KnjigaDao();
            autorController = new AutorController(autorDao, knjigaDao);
            knjigaController = new KnjigaController(autorDao, knjigaDao);

            //Prozor zauzima 3/4 ekrana
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            //Tabele prikazuju ove dve liste  
            AutoriGrid.ItemsSource = autori;
            KnjigeGrid.ItemsSource = knjige;

            //Prijavljujemo prozor kao posmatraca
            autorController.Subscribe(this);
            knjigaController.Subscribe(this);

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
        }

        //Tab 0 = Posetioci, 1 = Autori, 2 = Knjige
        private void DodajDugme_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 1)
            {
                DodajAutora();
            }
            else
            {
                MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.");
            }
        }

        private void IzmeniDugme_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 1)
            {
                IzmeniAutora();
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

        //Otvara dijalog popunjen izabranim autorom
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
    }
}