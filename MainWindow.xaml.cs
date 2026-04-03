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

namespace Calculator
{
    public partial class MainWindow : Window
    {
        public string sign = "", n1 = "", n2 = "";
        public bool nextIsDelete = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void bNumber_Click(object sender, RoutedEventArgs e)
        {
            string num = ((Button)sender).Content.ToString();
            if (screen.Content.ToString() == "0") screen.Content = num;
            else screen.Content += num;
            if(nextIsDelete)
            {
                screen.Content = num;
                nextIsDelete = false;
            }
        }
        private void bOperation_Click(object sender, RoutedEventArgs e)
        {
            if (n1 == "")
            {
                sign = ((Button)sender).Content.ToString();
                n1 = screen.Content.ToString();
                screen.Content = "0";
                equation.Content += n1 + " " + sign + " ";
            }
            else
            {
                n2 = screen.Content.ToString();
                screen.Content = "0";
                equation.Content += n2 + " ";
                result();
                sign = ((Button)sender).Content.ToString();
                equation.Content += sign + " ";
            }
        }
        private void bEquals_Click(object sender, RoutedEventArgs e)
        {
            if (n1 != "" && n2 == "")
            {
                n2 = screen.Content.ToString();
                screen.Content = "0";
                equation.Content += n2 + " ";
                result();
                sign = "";
            }
        }
        private void bC_Click(object sender, RoutedEventArgs e)
        {
            screen.Content = "0";
            equation.Content = "";
            sign = "";
            n1 = "";
            n2 = "";
        }
        private void result()
        {
            if (n1 != "" && n2 != "")
            {
                switch (sign)
                {
                    case "+":
                        {
                            n1 = (Convert.ToInt32(n1) + Convert.ToInt32(n2)).ToString();
                            break;
                        }
                    case "-":
                        {
                            n1 = (Convert.ToInt32(n1) - Convert.ToInt32(n2)).ToString();
                            break;
                        }
                    case "*":
                        {
                            n1 = (Convert.ToInt32(n1) * Convert.ToInt32(n2)).ToString();
                            break;
                        }
                    case "/":
                        {
                            n1 = Math.Round(Convert.ToDouble(n1) / Convert.ToDouble(n2)).ToString();
                            if(n1 == "NaN") n1 = "0";
                            break;
                        }
                }
                screen.Content = n1;
                equation.Content += "= " + n1 + " ";
                n2 = "";
                nextIsDelete = true;
            }
        }
    }
}
