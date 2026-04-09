using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;

namespace Lab03
{
    public partial class StudentListDataReaderWindow : Window
    {
        public StudentListDataReaderWindow()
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

                // 🔴 IMPORTANTE: DataReader necesita conexión abierta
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

                // 🔹 Se asigna la lista al DataGrid
                dgStudents.ItemsSource = students;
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