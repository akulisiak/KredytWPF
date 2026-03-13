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

namespace KredytWPF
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

        private void kwotaSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            wartoscSlideraKwotyLabel.Content = $"{Math.Round(e.NewValue, 2)} zł";
        }

        private void ratySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            wartoscSlideraRatyLabel.Content = $"{Math.Round(e.NewValue, 2)} zł";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Kredyt kredyt = new Kredyt(kwotaSlider.Value, ratySlider.Value);
            wynikText.Text = kredyt.AlgorytmObliczajacy(); 

        }
    }
}