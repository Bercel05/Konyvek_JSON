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


    }
}