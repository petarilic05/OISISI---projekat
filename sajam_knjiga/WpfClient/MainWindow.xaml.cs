using System.Windows;
using Core.DAO;
using Core.Models;
using Core.Services;
using WpfClient.Views;

namespace WpfClient
{
    public partial class MainWindow : Window
    {
        private AutorDao autorDao = new AutorDao();
        private KnjigaDao knjigaDao = new KnjigaDao();
        private AutorService autorService;
        private KnjigaService knjigaService;

        public MainWindow()
        {
            InitializeComponent();

            autorService = new AutorService(autorDao, knjigaDao);
            knjigaService = new KnjigaService(autorDao, knjigaDao);

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            AutoriGrid.ItemsSource = autorDao.GetAll();
            KnjigeGrid.ItemsSource = knjigaDao.GetAll();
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

        private void DodajAutora()
        {
            AutorDialog dijalog = new AutorDialog();
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                autorDao.Add(dijalog.NoviAutor);
                OsveziAutore();
            }
        }

        private void IzmeniAutora()
        {
            Autor? izabran = AutoriGrid.SelectedItem as Autor;
            if (izabran == null)
            {
                MessageBox.Show("Izaberite autora u tabeli.", "Izmena autora");
                return;
            }

            AutorDialog dijalog = new AutorDialog(izabran);
            dijalog.Owner = this;

            if (dijalog.ShowDialog() == true)
            {
                autorDao.Update(dijalog.NoviAutor);
                OsveziAutore();
            }
        }

        private void ObrisiAutora()
        {
            Autor? izabran = AutoriGrid.SelectedItem as Autor;
            if (izabran == null)
            {
                MessageBox.Show("Izaberite autora u tabeli.", "Brisanje autora");
                return;
            }

            //Referencijalna zavisnost (autor ne sme biti jedini autor neke knjige)
            if (!autorService.MozeDaSeObrise(izabran.Id))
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
                autorService.ObrisiAutora(izabran.Id);
                OsveziAutore();
            }
        }

        private void ObrisiKnjigu()
        {
            Knjiga? izabrana = KnjigeGrid.SelectedItem as Knjiga;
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
                knjigaService.ObrisiKnjigu(izabrana.Isbn);
                OsveziKnjige();
            }
        }

        //Osvezavanje tabela (ponovo postavimo izvor podataka)
        private void OsveziAutore()
        {
            AutoriGrid.ItemsSource = null;
            AutoriGrid.ItemsSource = autorDao.GetAll();
        }

        private void OsveziKnjige()
        {
            KnjigeGrid.ItemsSource = null;
            KnjigeGrid.ItemsSource = knjigaDao.GetAll();
        }
    }
}