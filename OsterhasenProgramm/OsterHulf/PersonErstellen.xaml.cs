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
using System.Windows.Shapes;
using System.Globalization;

namespace OsterHulf
{
    /// <summary>
    /// Interaktionslogik für PersonErstellen.xaml
    /// </summary>
    public partial class PersonErstellen : Window
    {
        public string PersonName { get; private set; }
        public double Longitude { get; private set; }
        public double Latitude { get; private set; }
        public PersonErstellen()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(LongiTb.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double lon) &&
        double.TryParse(LattiTb.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double lat))
            {
                PersonName = NameTb.Text;
                Longitude = lon;
                Latitude = lat;

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Bitte Longitude und Latitude mit Punkt eingeben, z. B. 16.309652");
            }
        }
    }
}
