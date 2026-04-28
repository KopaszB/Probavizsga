using System;
using System.Collections.Generic;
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
using NetworkHelper;
using probavizsga;

namespace probavizsgaWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            cb_modellek.ItemsSource = Backend.GET("http://localhost:3000/telefonok").Send().As<List<Telefon>>();
            cb_modellek.DisplayMemberPath = "modell";
            cb_modellek.SelectedIndex = 0;

        }

        private void Cb_modellek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Telefon telefon = cb_modellek.SelectedItem as Telefon;
            tbl_marka.Text = telefon.marka_nev;
            tbl_modell.Text = telefon.modell;
            tbl_ujAr.Text = telefon.uj_ar.ToString();
            tbl_hasznaltAr.Text = telefon.hasznalt_ar.ToString();
            tbl_tipus.Text = telefon.okostelefon == 1 ? "Okostelefon" : "Buta telefon";
            tbl_kijelzo.Text = telefon.kijelzo_merete.ToString();
            tbl_leiras.Text = telefon.leiras;
        }

        private void Btn_kereses_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lb_talalat.ItemsSource = "";
                if (string.IsNullOrWhiteSpace(tbx_minAr.Text) || string.IsNullOrWhiteSpace(tbx_maxAr.Text))
                {
                    MessageBox.Show("A keresőmezők nem lehetnek üresek!");
                }
                else
                {
                    List<Telefon> valasz = Backend.POST("http://localhost:3000/telefonUjArKereses").
                        Body(new
                        {
                            minimum = int.Parse(tbx_minAr.Text),
                            maximum = int.Parse(tbx_maxAr.Text)
                        }).Send().As<List<Telefon>>();
                    lb_talalat.ItemsSource = valasz;
                    lb_talalat.DisplayMemberPath = "talalat";
                    

                }

            }
            catch (FormatException)
            {
                MessageBox.Show("A bevitelimezőkbe csak számot lehet megadni!");
            }
            catch (Exception)
            {
                MessageBox.Show("Nincs találat vagy hiba!");
            }
        }
    }
}
