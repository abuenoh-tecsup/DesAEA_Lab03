using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab03
{
    public partial class ProductListDataReaderWindow : Window
    {
        public ProductListDataReaderWindow()
        {
            InitializeComponent();
        }

        private void BtnCargar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(
                    "Data Source=localhost;Initial Catalog=Tecsup2026DB;Integrated Security=True;TrustServerCertificate=True"
                ))
                {
                    connection.Open();

                    SqlCommand command = new SqlCommand("SELECT * FROM Products", connection);

                    // 🔴 DataReader necesita conexión abierta
                    SqlDataReader reader = command.ExecuteReader();

                    List<Product> products = new List<Product>();

                    while (reader.Read())
                    {
                        Product product = new Product
                        {
                            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                            Name = reader["Name"].ToString(),
                            Price = reader.GetDecimal(reader.GetOrdinal("Price"))
                        };

                        products.Add(product);
                    }

                    // 🔹 Se asigna la lista al DataGrid
                    dgProducts.ItemsSource = products;
                }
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