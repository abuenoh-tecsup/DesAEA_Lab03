using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab03
{
    public partial class StudentSearchWindow : Window
    {
        public StudentSearchWindow()
        {
            InitializeComponent();
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string texto = txtBuscar.Text.Trim();

                SqlConnection connection = new SqlConnection(
                    "Data Source=localhost;Initial Catalog=Tecsup2026DB;Integrated Security=True;TrustServerCertificate=True"
                );

                connection.Open();

                // 🔍 Consulta con parámetro (BUENA PRÁCTICA)
                SqlCommand command = new SqlCommand(
                    "SELECT * FROM Students WHERE FirstName LIKE @texto",
                    connection
                );

                command.Parameters.AddWithValue("@texto", "%" + texto + "%");

                SqlDataReader reader = command.ExecuteReader();

                List<Student> students = new List<Student>();

                while (reader.Read())
                {
                    Student student = new Student
                    {
                        StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString()
                    };

                    students.Add(student);
                }

                connection.Close();

                dgStudents.ItemsSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtBuscar.Text = "";
            dgStudents.ItemsSource = null;
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}