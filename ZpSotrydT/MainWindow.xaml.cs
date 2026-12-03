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

namespace ZpSotrydT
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

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double x = double.Parse(txtX.Text);
                double y = double.Parse(txtY.Text);
                double z = double.Parse(txtZ.Text);

                if (x < 0 || y < 0 || z < 0)
                {
                    MessageBox.Show("Проверьте введенные данные!");
                    return;
                }

                double S = x + y + z;
                string result = $"Общий доход: {S:F2} руб.\n";

                if (x < y)
                {
                    result += "Рост дохода:";
                } 
                else
                {
                    if (z == 0)
                    {
                        MessageBox.Show("Невозможно вычислитиь K: z равно нулю! ");
                        return;
                    }

                    double K = (y + z) / x;
                    result += $"Коэффицент K= {K:F2}";
                }

                txtResult.Text = result;
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные числовые значения!");
            }      
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtX.Clear();
            txtY.Clear();
            txtZ.Clear();
        }
    }
}
