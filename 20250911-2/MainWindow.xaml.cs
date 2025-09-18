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

namespace _20250911_2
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
private void Button1_Click(object sender, RoutedEventArgs e)
        {
            int n;
            if (!int.TryParse(TextBox.Text, out n) || n < 0)
            {
                MessageBox.Show("輸入一個正整數", "輸入錯誤");
                return;
            }
            //int n=Convert.ToInt32(((TextBox)sender).Text);
            TextBox.Clear();
            string result = " ";

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {

                    result += $"{i}={j}={i*j}".PadLeft(15);
                }
                result += "\n";

            }
            TextBox2.Text = result;
        }

        private void TextBox_ContextMenuClosing(object sender, ContextMenuEventArgs e)
        {

        }

        private void Label_ContextMenuClosing(object sender, ContextMenuEventArgs e)
        {

        }

        private void TextBox2_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}