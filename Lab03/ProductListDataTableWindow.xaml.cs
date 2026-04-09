using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace Lab03
{
    public partial class ProductListDataTableWindow : Window
    {
        public ProductListDataTableWindow()
        {
            InitializeComponent();
        }

        private void BtnCargar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SqlConnection connection = new SqlConnection(
                    "Data Source=localhost;Initial Catalog=Tecsup2026DB;Integrated Security=True;TrustServerCertificate=True"
                );

                connection.Open();

                // 🔹 Consulta a PRODUCTS
                SqlCommand command = new SqlCommand("SELECT * FROM Products", connection);

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                DataTable dataTable = new DataTable();

                // 🔵 Modo desconectado
                adapter.Fill(dataTable);

                connection.Close();

                // 🔹 Mostrar en DataGrid
                dgProducts.ItemsSource = dataTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            dgProducts.ItemsSource = null;
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}