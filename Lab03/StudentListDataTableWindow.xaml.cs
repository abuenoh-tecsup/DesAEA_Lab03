using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace Lab03
{
    public partial class StudentListDataTableWindow : Window
    {
        public StudentListDataTableWindow()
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

                SqlCommand command = new SqlCommand("SELECT * FROM Students", connection);

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                DataTable dataTable = new DataTable();

                // 🔹 Se llena en memoria (modo desconectado)
                adapter.Fill(dataTable);

                connection.Close();

                // 🔹 Se muestra en el DataGrid
                dgStudents.ItemsSource = dataTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            dgStudents.ItemsSource = null;
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}