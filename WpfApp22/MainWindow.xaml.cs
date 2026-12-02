using System.Collections.ObjectModel;
using System.Data;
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

namespace WpfApp22
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            const int N = 3;
            int[,] matrix = new int[N, N];
            Random rnd = new();

            // Заполнение матрицы
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    matrix[i, j] = rnd.Next(-10, 10);

            // Вывод в WPF DataGrid через список анонимных объектов
            var rows = new List<object>();
            for (int i = 0; i < N; i++)
            {
                rows.Add(new
                {
                    Col1 = matrix[i, 0],
                    Col2 = matrix[i, 1],
                    Col3 = matrix[i, 2]
                });
            }
            dgMatrix.ItemsSource = rows;

            // Сумма второй строки
            int sumRow2 = 0;
            for (int j = 0; j < N; j++)
                sumRow2 += matrix[1, j];

            // Произведение первого столбца
            int multCol1 = 1;
            for (int i = 0; i < N; i++)
                multCol1 *= matrix[i, 0];

            // Вывод результатов
            txtResult.Text =
                $"Сумма элементов второй строки: {sumRow2}\n" +
                $"Произведение элементов первого столбца: {multCol1}";
        }
    }
}