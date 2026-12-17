using System.Windows;
using Core.DAO;
using Core.Models;
using WpfClient.Views;

namespace WpfClient
{
    public partial class MainWindow : Window
    {
        private AutorDao autorDao = new AutorDao();
        private KnjigaDao knjigaDao = new KnjigaDao();

        public MainWindow()
        {
            InitializeComponent();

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

        private void DodajAutora()
        {
            AutorDialog dijalog = new AutorDialog();
            dijalog.Owner = this;   //dijalog je centriran u odnosu na glavni prozor

            if (dijalog.ShowDialog() == true)
            {
                autorDao.Add(dijalog.NoviAutor);
                OsveziAutore();
            }
        }

        private void IzmeniAutora()
        {
            //Autor koji je oznacen u tabeli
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

        //Osvezavanje tabele autora: ponovo postavimo izvor podataka
        private void OsveziAutore()
        {
            AutoriGrid.ItemsSource = null;
            AutoriGrid.ItemsSource = autorDao.GetAll();
        }
    }
}