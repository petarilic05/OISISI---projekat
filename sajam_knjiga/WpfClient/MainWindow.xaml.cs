using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Core.DAO;
using Core.Models;
using Core.Services;
using WpfClient.Views;
using System.ComponentModel;
using System.Windows.Input;

namespace WpfClient
{
    public partial class MainWindow : Window
    {
        private AutorDao autorDao = new AutorDao();
        private KnjigaDao knjigaDao = new KnjigaDao();
        private AutorService autorService;
        private KnjigaService knjigaService;

        //Poslednji upit za pretragu na svakom tabu
        private string autoriUpit = "";
        private string knjigeUpit = "";

        //Paginacija: najvise 16 entiteta po strani, brojanje strana pocinje od 0
        private const int VelicinaStrane = 16;
        private int autoriStrana = 0;
        private int knjigeStrana = 0;

        //Pamcenje poslednjeg sortiranja autora
        private string? aktivnaKolonaAutora = null;
        private ListSortDirection? smerSortiranjaAutora = null;

        //Pamcenje poslednjeg sortiranja knjiga
        private string? aktivnaKolonaKnjiga = null;
        private ListSortDirection? smerSortiranjaKnjiga = null;


        public MainWindow()
        {
            InitializeComponent();

            autorService = new AutorService(autorDao, knjigaDao);
            knjigaService = new KnjigaService(autorDao, knjigaDao);

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            OsveziAutore();
            OsveziKnjige();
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

        //Pretraga vazi za tab koji je trenutno otvoren
        private void PretragaDugme_Click(object sender, RoutedEventArgs e)
        {
            if (Tabovi.SelectedIndex == 1)
            {
                autoriUpit = PretragaTextBox.Text;
                autoriStrana = 0;
                OsveziAutore();
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                knjigeUpit = PretragaTextBox.Text;
                knjigeStrana = 0;
                OsveziKnjige();
            }
            else
            {
                MessageBox.Show("Pretraga za ovaj tab još nije implementirana.");
            }
        }

        //Pri promeni taba polje za pretragu prikazuje upit tog taba
        private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Ignorisemo događaje koji dolaze iz tabela unutar tabova
            if (e.Source != Tabovi)
            {
                return;
            }

            if (Tabovi.SelectedIndex == 1)
            {
                PretragaTextBox.Text = autoriUpit;
            }
            else if (Tabovi.SelectedIndex == 2)
            {
                PretragaTextBox.Text = knjigeUpit;
            }
            else
            {
                PretragaTextBox.Text = "";
            }
        }

        //Akceleratori (precice sa tastature): sve idu uz taster Ctrl
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control)
            {
                return;
            }

            if (e.Key == Key.N)
            {
                DodajDugme_Click(sender, e);
                e.Handled = true;
            }
            else if (e.Key == Key.E)
            {
                IzmeniDugme_Click(sender, e);
                e.Handled = true;
            }
            else if (e.Key == Key.D)
            {
                ObrisiDugme_Click(sender, e);
                e.Handled = true;
            }
            else if (e.Key == Key.F)
            {
                //Ctrl+F prebacuje kursor u polje za pretragu
                PretragaTextBox.Focus();
                PretragaTextBox.SelectAll();
                e.Handled = true;
            }
        }

        //Taster Enter u polju za pretragu pokrece pretragu
        private void PretragaTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PretragaDugme_Click(sender, e);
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

        //Osvezavanje tabele autora

        private void OsveziAutore()
        {
            //Prvo ucitavamo autore prema kriterijumu pretrage
            List<Autor> prikaz = autorService.Pretrazi(autoriUpit);

            //Ako postoji aktivno sortiranje, ponovo ga primenjujemo
            if (aktivnaKolonaAutora != null && smerSortiranjaAutora != null)
            {
                bool rastuce = smerSortiranjaAutora == ListSortDirection.Ascending;

                autorService.Sortiraj(prikaz, aktivnaKolonaAutora, rastuce);
            }

            //Paginacija: broj strana (zaokruzeno navise, najmanje 1)
            int ukupnoStrana = (prikaz.Count + VelicinaStrane - 1) / VelicinaStrane;
            if (ukupnoStrana == 0)
            {
                ukupnoStrana = 1;
            }

            //Ako trenutna strana vise ne postoji (npr. posle brisanja), vracamo se na poslednju
            if (autoriStrana > ukupnoStrana - 1)
            {
                autoriStrana = ukupnoStrana - 1;
            }

            //Izdvajamo samo autore sa trenutne strane
            int pocetak = autoriStrana * VelicinaStrane;
            int broj = prikaz.Count - pocetak;
            if (broj > VelicinaStrane)
            {
                broj = VelicinaStrane;
            }
            List<Autor> stranica = prikaz.GetRange(pocetak, broj);

            AutoriGrid.ItemsSource = null;
            AutoriGrid.ItemsSource = stranica;

            //Prikaz broja strane i ukljucivanje/iskljucivanje dugmadi
            AutoriStranaTekst.Text = "Strana " + (autoriStrana + 1) + " / " + ukupnoStrana;
            AutoriPrethodnaDugme.IsEnabled = autoriStrana > 0;
            AutoriSledecaDugme.IsEnabled = autoriStrana < ukupnoStrana - 1;

            // Vracamo indikator sortiranja na odgovarajucu kolonu.
            foreach (DataGridColumn kolona in AutoriGrid.Columns)
            {
                kolona.SortDirection = null;

                if (kolona.SortMemberPath == aktivnaKolonaAutora)
                {
                    kolona.SortDirection = smerSortiranjaAutora;
                }
            }
        }


        //Osvezavanje tabele knjiga
        private void OsveziKnjige()
        {
            //Prvo ucitavamo knjige prema kriterijumu pretrage
            List<Knjiga> prikaz = knjigaService.Pretrazi(knjigeUpit);

            //Ako postoji aktivno sortiranje, ponovo ga primenjujemo
            if (aktivnaKolonaKnjiga != null && smerSortiranjaKnjiga != null)
            {
                bool rastuce = smerSortiranjaKnjiga == ListSortDirection.Ascending;

                knjigaService.Sortiraj(prikaz, aktivnaKolonaKnjiga, rastuce);
            }

            //Osvezavamo prikaz
            //Paginacija: broj strana (zaokruzeno navise, najmanje 1)
            int ukupnoStrana = (prikaz.Count + VelicinaStrane - 1) / VelicinaStrane;
            if (ukupnoStrana == 0)
            {
                ukupnoStrana = 1;
            }

            if (knjigeStrana > ukupnoStrana - 1)
            {
                knjigeStrana = ukupnoStrana - 1;
            }

            //Izdvajamo samo knjige sa trenutne strane
            int pocetak = knjigeStrana * VelicinaStrane;
            int broj = prikaz.Count - pocetak;
            if (broj > VelicinaStrane)
            {
                broj = VelicinaStrane;
            }
            List<Knjiga> stranica = prikaz.GetRange(pocetak, broj);

            KnjigeGrid.ItemsSource = null;
            KnjigeGrid.ItemsSource = stranica;

            KnjigeStranaTekst.Text = "Strana " + (knjigeStrana + 1) + " / " + ukupnoStrana;
            KnjigePrethodnaDugme.IsEnabled = knjigeStrana > 0;
            KnjigeSledecaDugme.IsEnabled = knjigeStrana < ukupnoStrana - 1;

            //Vracamo indikator sortiranja na odgovarajucu kolonu
            foreach (DataGridColumn kolona in KnjigeGrid.Columns)
            {
                kolona.SortDirection = null;

                if (kolona.SortMemberPath == aktivnaKolonaKnjiga)
                {
                    kolona.SortDirection = smerSortiranjaKnjiga;
                }
            }
        }

        //Sortiranje autora klikom na zaglavlje kolone
        private void AutoriGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            string kolona = e.Column.SortMemberPath;

            //Ako je kliknuta druga kolona, pocinjemo rastuce sortiranje
            //Ako je ista kolona, menjamo smer sortiranja
            if (aktivnaKolonaAutora != kolona)
            {
                smerSortiranjaAutora = ListSortDirection.Ascending;
            }
            else
            {
                smerSortiranjaAutora =
                    smerSortiranjaAutora == ListSortDirection.Ascending
                        ? ListSortDirection.Descending
                        : ListSortDirection.Ascending;
            }

            aktivnaKolonaAutora = kolona;

            //Sprecavamo automatsko sortiranje WPF DataGrid-a
            e.Handled = true;

            autoriStrana = 0;

            //Osvezavanje automatski primenjuje sacuvano sortiranje
            OsveziAutore();
        }


        // Sortiranje knjiga klikom na zaglavlje kolone
        private void KnjigeGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            string kolona = e.Column.SortMemberPath;

            //Ako je kliknuta druga kolona, pocinjemo rastuce sortiranje
            //Ako je ista kolona, menjamo smer sortiranja
            if (aktivnaKolonaKnjiga != kolona)
            {
                smerSortiranjaKnjiga = ListSortDirection.Ascending;
            }
            else
            {
                smerSortiranjaKnjiga =
                    smerSortiranjaKnjiga == ListSortDirection.Ascending
                        ? ListSortDirection.Descending
                        : ListSortDirection.Ascending;
            }

            aktivnaKolonaKnjiga = kolona;

            //Sprecavamo automatsko sortiranje WPF DataGrid-a
            e.Handled = true;

            knjigeStrana = 0;

            //Osvezavanje automatski primenjuje sacuvano sortiranje
            OsveziKnjige();
        }

        //Dugmad za prelazak izmedju strana
        private void AutoriPrethodna_Click(object sender, RoutedEventArgs e)
        {
            autoriStrana--;
            OsveziAutore();
        }

        private void AutoriSledeca_Click(object sender, RoutedEventArgs e)
        {
            autoriStrana++;
            OsveziAutore();
        }

        private void KnjigePrethodna_Click(object sender, RoutedEventArgs e)
        {
            knjigeStrana--;
            OsveziKnjige();
        }

        private void KnjigeSledeca_Click(object sender, RoutedEventArgs e)
        {
            knjigeStrana++;
            OsveziKnjige();
        }

    }
}