using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace Konyvek_JSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            try
            {
                string konyvekString = File.ReadAllText("konyvek.json");
                var root = JsonSerializer.Deserialize<KonyvtarRoot>(konyvekString);
                konyvek = root?.konyvtar ?? new List<Konyv>();
                KonyvDataGrid.ItemsSource = konyvek;
            }
            catch (Exception e)
            {
                MessageBox.Show($"Hiba történt a könyvek betöltésekor: {e.Message}");
            }
        }
        private void Kiir()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            var root = new KonyvtarRoot { konyvtar = konyvek };
            string fajlba = JsonSerializer.Serialize(root, options);
            File.WriteAllText("konyvek.json", fajlba);
        }
        private void AddKonyv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Kiado ujKiado = new Kiado(
                    KiadoNevTextBox.Text,
                    int.Parse(KiadasEvTextBox.Text),
                    OrszagTextBox.Text
                );

                Konyv uj = new Konyv(
                    CimTextBox.Text,
                    SzerzokTextBox.Text.Split(',').ToList(),
                    ujKiado,
                    int.Parse(OldalszamTextBox.Text),
                    KategoriakTextBox.Text.Split(',').ToList(),

                    int.Parse(ArTextBox.Text),
                    ElkeszultCheckBox.IsChecked == true
                );

                konyvek.Add(uj);
                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hibás adatbevitel: {ex.Message}");
            }
        }
        private void DeleteKonyv_Click(object sender, RoutedEventArgs e)
        {
            if (KonyvDataGrid.SelectedItem is Konyv)
            {
                var k = KonyvDataGrid.SelectedItem as Konyv;
                konyvek.Remove(k);
                KonyvDataGrid.Items.Refresh();
                Kiir();
            }
        }




    }


}
