using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Windows;
using System.Data;
using System;

namespace NeptunoApp
{
    public partial class MainWindow : Window
    {
        private string connectionString = "Data Source=LAB1502-022\\SQLEXPRESS;Initial Catalog=Neptuno;User ID=DayanaTec;Password=123456;TrustServerCertificate=true";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            List<Proveedor> proveedoresEncontrados = new List<Proveedor>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand("usp_BuscarProveedores", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@nombreContacto", txtNombreContacto.Text ?? "");
                command.Parameters.AddWithValue("@ciudad", txtCiudad.Text ?? "");

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        Proveedor proveedor = new Proveedor
                        {
                            IdProveedor = Convert.ToInt32(reader["IdProveedor"]),
                            NombreCompañia = reader["NombreCompañia"].ToString(),
                            NombreContacto = reader["NombreContacto"].ToString(),
                            CargoContacto = reader["CargoContacto"].ToString(),
                            Ciudad = reader["Ciudad"].ToString(),
                            Pais = reader["Pais"].ToString()
                        };
                        proveedoresEncontrados.Add(proveedor);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar proveedores: " + ex.Message);
                }
            }
            dgProveedores.ItemsSource = proveedoresEncontrados;
        }
    }
}