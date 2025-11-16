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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double x;
        private bool xAssigned = false;
        private double y;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnSend(object sender, RoutedEventArgs e)
        {
            Update();
        }

        private void KeyPress(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Update();
                e.Handled = true;
            }

        }
        private void Update()
        {
            if (string.IsNullOrEmpty(Input.Text)) Error.Text = "Empty";
            else if (!double.TryParse(Input.Text, out double num)) Error.Text = "Not a number";
            else
            {
                Error.Text = "";
                Input.Text = Input.Text.Replace(',', '.');

                if (!xAssigned)
                {
                    Prompt.Text = "Type in another one";
                    x = double.Parse(Input.Text);
                    xAssigned = true;
                    Result.Text = string.Empty;
                }
                else
                {
                    Prompt.Text = "Type in some number";
                    y = double.Parse(Input.Text);
                    xAssigned = false;

                    Result.Text = $"{x} x {y} = {x * y}";
                }
                Input.Text = string.Empty;
            }
        }
    }
}