using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KonyvtariBeiratkozas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_regisztracio_Click(object sender, RoutedEventArgs e)
        {

            string nev = "Nincs név megadva";
            if(tb_nev.Text != "")
            {
                nev = tb_nev.Text;
            }

            int kor = 0;
            if(tb_eletkor.Text != "")
            {
                kor = Convert.ToInt32(tb_eletkor.Text);
            }

            string mufaj = "Nincs műfaj megadva";
            if(cmb_mufaj.SelectedItem != null)
            {
                mufaj = cmb_mufaj.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Nincs kiválasztva műfaj!", "üzenet", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            List<string> feliratkozas = new List<string>();
            if(cb_hirlevel.IsChecked == true)
            {
                feliratkozas.Add("Hírlevél");
            }

            if(cb_sms.IsChecked == true)
            {
                feliratkozas.Add("SMS");
            }

            string feliratkozasString =  feliratkozas.Count > 0? string.Join(", ", feliratkozas):"Nincs felirakozva";

            string tipus = "Nincs típus megadva";
            if(rb_diak.IsChecked == true)
            {
                tipus = "Diák";
            }
            else if (rb_normal.IsChecked == true)
            {
                tipus = "Normál";
            }
            else if (rb_nyugdijas.IsChecked == true)
            {
                tipus = "Nyugdíjas";
            }
            else
            {
                MessageBox.Show("Nincs kiválasztva típus!", "üzenet", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            

            Olvaso olvaso = new Olvaso(nev, kor, mufaj, feliratkozasString,tipus );

            File.AppendAllText("olvasok.txt", $"{olvaso.Nev};{olvaso.Kor};{olvaso.Mufaj};{olvaso.Feliratkozas};{olvaso.Tipus}\n");
        }
    }
}