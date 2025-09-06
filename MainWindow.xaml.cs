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

namespace работы_для_gita
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Reshi_primer(object sender, RoutedEventArgs e)
        {
            double a = double.Parse(X.Text);
            double b = double.Parse(Y.Text);
            double c = double.Parse(Z.Text);
            double x = double.Parse(B.Text);
            double otvet = (b+Math.Sqrt(Math.Pow(x, 2)+4*a*c))/2*a - Math.Pow(a,3) * c + Math.Pow(b,-2);
            otvetlabel.Content = otvet;
        }
    }
}
