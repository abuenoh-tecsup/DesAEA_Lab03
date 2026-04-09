using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab03
{
    public partial class ProductSearchWindow : Window
    {
        public ProductSearchWindow()
        {
            InitializeComponent();
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 🔹 Validar inputs
                if (string.IsNullOrWhiteSpace(txtPrecioMin.Text) ||
                    string.IsNullOrWhiteSpace(txtPrecioMax.Text))
                {
                    MessageBox.Show("Ingrese ambos valores de precio.");
                    return;
                }

                // 🔹 Convertir a decimal
                decimal precioMin = Convert.ToDecimal(txtPrecioMin.Text);
                decimal precioMax = Convert.ToDecimal(txtPrecioMax.Text);

                SqlConnection connection = new SqlConnection(
                    "Data Source=localhost;Initial Catalog=Tecsup2026DB;Integrated Security=True;TrustServerCertificate=True"
                );

                connection.Open();

                // 🔍 Consulta con rango
                SqlCommand command = new SqlCommand(
                    "SELECT * FROM Products WHERE Price BETWEEN @min AND @max",
                    connection
                );

                // 🔹 Parámetros (BUENA PRÁCTICA)
                command.Parameters.AddWithValue("@min", precioMin);
                command.Parameters.AddWithValue("@max", precioMax);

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

                connection.Close();

                // 🔹 Mostrar en DataGrid
                dgProducts.ItemsSource = products;
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingrese valores numéricos válidos en los precios.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtPrecioMin.Text = "";
            txtPrecioMax.Text = "";
            dgProducts.ItemsSource = null;
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}