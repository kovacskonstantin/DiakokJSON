using System.IO;
using System.Text;
using System.Text.Encodings.Web;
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

namespace DiakokJSON
{
    public class Diak
    {
        /*
        {
            "név": { "keresztnév": "Anna", "vezetéknév": "Nagy" },
            "telefonszám": "+36301234567",
            "emailcím": "anna.nagy@example.com",
            "zsebpénz": 5000,
            "telefonTípus": "android"
        },
         */

        public Nev név { get; set; }

        public String telefonszám { get; set; }

        public String emailcím {  get; set; }

        public int zsebpénz { get; set; }

        public String telefonTípus {  get; set; }

        public Diak(Nev név, string telefonszám,string emailcím, int zsebpénz, string telefontípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefontípus;
        }
    }

    public class Nev
    {
        public string keresztnév { get; set; }

        public string vezetéknév { get; set; }

        public override string? ToString()
        {
            return vezetéknév +" "+ keresztnév;
        }

        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        List<Diak> diakok;
        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(jsonfile);
            dataGrid.ItemsSource = diakok;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Nev nev = new Nev(keresztnev.Text, vezeteknev.Text);
                Diak ujdiak = new Diak(nev, telefon.Text, email.Text, int.Parse(zsebpenz.Text), telefontipus.Text);
                diakok.Add(ujdiak);
                jsonkiiras();
                dataGrid.Items.Refresh();
        
            }
            catch(Exception ex) 
            { 
                MessageBox.Show(ex.Message, "Hiba",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<List<Diak>>(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }
        private void torles(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak)
            {
                diakok.Remove((Diak)dataGrid.SelectedItem);
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            torles(sender, e);
            hozzaadas(sender, e);
            vezeteknev.Text = "";
            keresztnev.Text = "";
            telefon.Text = "";
            email.Text = "";
            zsebpenz.Text = "";
            telefontipus.SelectedIndex = -1;
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak)
            {
                Diak d = (Diak)dataGrid.SelectedItem;
                vezeteknev.Text = d.név.vezetéknév;
                keresztnev.Text = d.név.keresztnév;
                telefon.Text = d.telefonszám;
                email.Text = d.emailcím;
                zsebpenz.Text = "" + d.zsebpénz;
                foreach(ComboBoxItem item in telefontipus.Items)
                {
                    if (item.Content.ToString().ToLower() == d.telefonTípus.ToLower())
                    {
                        telefontipus.SelectedItem = item;
                        break;
                    }
                }
            }
        }
    }
}