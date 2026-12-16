using System.Windows;
using Core.DAO;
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

        private void DodajDugme_Click(object sender, RoutedEventArgs e)
        {
            // Tab 0 = Posetioci, 1 = Autori, 2 = Knjige
            if (Tabovi.SelectedIndex == 1)
            {
                DodajAutora();
            }
            else
            {
                MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.");
            }
        }

        private void DodajAutora()
        {
            AutorDialog dijalog = new AutorDialog();
            dijalog.Owner = this;   // dijalog je centriran u odnosu na glavni prozor

            bool? rezultat = dijalog.ShowDialog();   // modalni dijalog
            if (rezultat == true)
            {
                autorDao.Add(dijalog.NoviAutor);

                // Osvežavanje tabele: ponovo postavimo izvor podataka
                AutoriGrid.ItemsSource = null;
                AutoriGrid.ItemsSource = autorDao.GetAll();
            }
        }
    }
}