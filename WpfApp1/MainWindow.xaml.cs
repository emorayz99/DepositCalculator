using System;
using System.Windows;

namespace DepositCalculator 
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtSum.Text, out double sum) || sum < 0)
            {
                MessageBox.Show("Пожалуйста, введите корректную числовую сумму.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtTerm.Text, out int term) || term < 0)
            {
                MessageBox.Show("Пожалуйста, введите корректный срок в месяцах (целое число).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(txtRate.Text, out double rate) || rate < 0)
            {
                MessageBox.Show("Пожалуйста, введите корректную процентную ставку.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double income = 0;

            double monthlyRateFraction = (rate / 100.0) / 12.0;

            
            if (rbSimple.IsChecked == true)
            {
                
                income = sum * (rate / 100.0) * (term / 12.0);
            }
            else if (rbCompound.IsChecked == true)
            {
                
                double totalSum = sum * Math.Pow(1 + monthlyRateFraction, term);
                income = totalSum - sum;
            }

            
            tbResult.Text = $"Доход по вкладу = {Math.Round(income, 2)}";
        }
    }
}
