using System.Windows;

namespace Lab03
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // 🔷 STUDENTS

        private void BtnStudentDataTable_Click(object sender, RoutedEventArgs e)
        {
            new StudentListDataTableWindow().Show();
        }

        private void BtnStudentDataReader_Click(object sender, RoutedEventArgs e)
        {
            new StudentListDataReaderWindow().Show();
        }

        private void BtnStudentSearch_Click(object sender, RoutedEventArgs e)
        {
            new StudentSearchWindow().Show();
        }

        // 🔶 PRODUCTS

        private void BtnProductDataTable_Click(object sender, RoutedEventArgs e)
        {
            new ProductListDataTableWindow().Show();
        }

        private void BtnProductDataReader_Click(object sender, RoutedEventArgs e)
        {
            new ProductListDataReaderWindow().Show();
        }

        private void BtnProductSearch_Click(object sender, RoutedEventArgs e)
        {
            new ProductSearchWindow().Show();
        }
    }
}