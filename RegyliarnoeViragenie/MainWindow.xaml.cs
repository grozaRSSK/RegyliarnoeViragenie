using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RegyliarnoeViragenie
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            inputTextBox1.PreviewTextInput += TextBox_PreviewTextInput;
            inputTextBox2.PreviewTextInput += TextBox_PreviewTextInput;
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            for (int i = 0; i < e.Text.Length; i++)
            {
                char c = e.Text[i];
                if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') ||
                      (c >= '0' && c <= '9') || c == ' '))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessTask1();
            ProcessTask2();
        }

        private void ProcessTask1()
        {
            string input = inputTextBox1.Text;

            string pattern = @"aa|aba";  // @"a(a|ba)" -> @"a(b)?a"

            MatchCollection matches = Regex.Matches(input, pattern);

            resultTextBox1.Text = $"Регулярное выражение: {pattern}\n\n";
            resultTextBox1.Text += $"Найдено совпадений: {matches.Count}\n\n";

            for (int i = 0; i < matches.Count; i++)
            {
                Match match = matches[i];
                resultTextBox1.Text += $"Строка: '{match.Value}'\n";
            }

            if (matches.Count == 0)
            {
                resultTextBox1.Text += "Совпадения не найдены.";
            }
        }

        private void ProcessTask2()
        {
            string input = inputTextBox2.Text;

            string pattern = @"a[3-7]a"; 

            MatchCollection matches = Regex.Matches(input, pattern);

            resultTextBox2.Text = $"Регулярное выражение: {pattern}\n\n";
            resultTextBox2.Text += $"Найдено совпадений: {matches.Count}\n\n";

            for (int i = 0; i < matches.Count; i++)
            {
                Match match = matches[i];
                resultTextBox2.Text += $"Строка: '{match.Value}'\n";
            }

            if (matches.Count == 0)
            {
                resultTextBox2.Text += "Совпадения не найдены.";
            }
        }

        private void AboutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Выполнил Громов Андрей Практическая работа №11: Использование регулярных выражений. Вариант 6: Дана строка 'aa aba abba abbba abca abea'.\r\n " +
                "Напишите регулярное выражение, которое найдет строки aa, aba.\r\n" +
                "Напишите регулярное выражение, которое найдет строки следующего вида: по краям стоят буквы 'a', а между ними - цифра от 3-х до 7-ми.");
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}