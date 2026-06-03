using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySqlConnector;
namespace Mozi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string kapcsolat =
            "server=localhost;database=mozi;uid=root;pwd=;";

        public MainWindow()
        {
            InitializeComponent();
            FilmekBetoltese();
        }

        private void FilmekBetoltese()
        {
            using (MySqlConnection conn = new MySqlConnection(kapcsolat))
            {
                conn.Open();
                string sql = "SELECT * FROM filmek";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgFilmek.ItemsSource = dt.DefaultView;
            }
        }

        private void btnKilepes_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnJegyek_Click(object sender, RoutedEventArgs e)
        {
            if (dgFilmek.SelectedItem == null)
            {
                MessageBox.Show("Válasszon filmet!");
                return;
            }

            DataRowView sor =
                (DataRowView)dgFilmek.SelectedItem;
            int filmId = Convert.ToInt32(sor["id"]);

            using (MySqlConnection conn = new MySqlConnection(kapcsolat))
            {
                conn.Open();

                string sql =
                    @"SELECT SUM(darab)
                      FROM jegyek
                      WHERE film_id=@filmid"
                ;
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@filmid", filmId);

                object eredmeny = cmd.ExecuteScalar();

                int db = 0;

                if (eredmeny != DBNull.Value)
                    db = Convert.ToInt32(eredmeny);

                MessageBox.Show(
                    $"Eladott jegyek száma: {db}");
            }
        }

        private void btnLegdragabb_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(kapcsolat))
            {
                conn.Open();

                string sql =
                    @"SELECT cim
                      FROM filmek
                      ORDER BY ar DESC
                      LIMIT 1"
                ;
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                string cim = cmd.ExecuteScalar().ToString();

                MessageBox.Show(
                    $"Legdrágább film: {cim}");
            }
        }
    }
}
