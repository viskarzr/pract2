using Lib_5;
using LibMas;
using Microsoft.Win32;
using System.Drawing;
using System.IO;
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
using WpfLibrary1;

namespace практическая_рпм2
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

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        int[,] matr;
        private void btnClean_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            matr = null;
            tbColomn.Clear();
            tbRow.Clear();
            tbDiapozon.Clear();
            tbRez.Clear();
        }

        private void miAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №2 \r\nРазработка и оформление алгоритма работы с двухмерным массивом. \r\nВариант №5: Дана матрица размера M × N. Для каждой строки матрицы с нечетным номером \r\n(1, 3, …) найти среднее арифметическое ее элементов. \r\n оператор не использовать.\r\nВыполнила: студентка гр.ИСП-31 \n Кирюшова В.");
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
           
            int colomn, row;
            bool f1 = Int32.TryParse(tbColomn.Text, out colomn);
            bool f2 = Int32.TryParse(tbRow.Text, out row);
            if (f1 && f2 == true)
            {
                Massiv.CrMatr(out matr, colomn, row);
                DataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
            }
            else
            {
                MessageBox.Show("Введите корректные значения");
            }
        }

        private void btnFull_Click(object sender, RoutedEventArgs e)
        {
            int colomn, row, RandMax;
            bool f1 = Int32.TryParse(tbColomn.Text, out colomn);
            bool f2 = Int32.TryParse(tbRow.Text, out row);
            bool f3 = Int32.TryParse(tbDiapozon.Text, out RandMax);
            if (f1 && f2 && f3 == true)
            {
               
                Massiv.InitMatr(out matr,row,colomn,RandMax);
                DataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
            }
            else
            {
                MessageBox.Show("Введите корректные значения");
            }
        }

        private void btnCalc_Click(object sender, RoutedEventArgs e)
        {
            int colomn, row;
            row = matr.GetLength(0);
            colomn = matr.GetLength(1);
            if(DataGrid.ItemsSource!=null)
            { 
                double[] result = ClassLib.ArthMatr(matr);


                tbRez.Text = string.Join(Environment.NewLine,
                    result.Select((avg, index) => $"Строка {index * 2 + 1}: {avg:F2}"));
            }
            else
            {
                MessageBox.Show("Заполните таблицу");
            }
        }


        private void miSave_Click(object sender, RoutedEventArgs e)
        {
            Massiv.SaveMatr(ref matr);
          
        }

        private void miOpen_Click(object sender, RoutedEventArgs e)
        {
            Massiv.OpMatr(ref matr);
            DataGrid.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
        }

        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            bool f1;
            int value;
            f1 = Int32.TryParse(((TextBox)e.EditingElement).Text, out value);
            if (f1 == true)
            {
                int indexColumn = e.Column.DisplayIndex;
                int indexRow = e.Row.GetIndex();
                matr[indexRow, indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);

            }
            else
            {
                MessageBox.Show("Введите корректные значения");
            }


        }
    }
    
}