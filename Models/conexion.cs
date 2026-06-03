using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using MySql.Data.MySqlClient; // Mantiene la librería de MySQL que agregaste

namespace WebApplication3.Models
{
    public class Conexion
    {
        // 1. Define la cadena de conexión fija hacia tu MySQL de Cochabamba
        // RECUERDA: Cambiar 'tu_password_mysql' por la contraseña real de tu usuario root
        private string cadena = "Server=localhost;Database=salon_nova;Uid=root;Pwd=Mysql.2026!;";

        private MySqlConnection conectar = new MySqlConnection();

        // 2. Método para abrir el canal de datos
        public MySqlConnection AbrirConexion()
        {
            try
            {
                conectar.ConnectionString = cadena;

                // Si la conexión ya está abierta, no la vuelve a abrir
                if (conectar.State == ConnectionState.Closed)
                {
                    conectar.Open();
                }
            }
            catch (Exception ex)
            {
                // Si hay un error (ej. MySQL apagado), te avisará aquí
                throw new Exception("Error al abrir la base de datos: " + ex.Message);
            }

            return conectar;
        }

        // 3. Método para cerrar el canal de datos y liberar memoria
        public void CerrarConexion()
        {
            try
            {
                if (conectar.State == ConnectionState.Open)
                {
                    conectar.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cerrar la base de datos: " + ex.Message);
            }
        }
    }
}