using System;
using System.Web.UI;
using MySql.Data.MySqlClient; // Para interactuar con tu motor MySQL
using WebApplication3.Models; // Para instanciar tu clase Conexion

namespace WebApplication3
{
    public partial class Login : System.Web.UI.Page
    {
        // Instanciamos el controlador de base de datos que hiciste en el paso anterior
        private Conexion conector = new Conexion();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Se ejecuta de manera automática cada vez que se carga la página web
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string correoInput = txtCorreo.Text.Trim();
            string contraseniaInput = txtContrasena.Text.Trim();

            // Validación superficial en el Servidor Web
            if (string.IsNullOrEmpty(correoInput) || string.IsNullOrEmpty(contraseniaInput))
            {
                lblMensajeError.Text = "Por favor, complete todos los campos obligatorios.";
                lblMensajeError.Visible = true;
                return;
            }

            try
            {
                // 1. Usamos tu método exacto para levantar la conexión activa de MySQL
                MySqlConnection conexionActiva = conector.AbrirConexion();

                // 2. Definimos la consulta mapeando tus columnas exactas (correo_electronico y contrasena)
                string query = "SELECT id_usuario, nombre, rol FROM usuario WHERE correo_electronico = @correo AND contrasena = @pass";

                using (MySqlCommand comando = new MySqlCommand(query, conexionActiva))
                {
                    // 3. Seguridad Avanzada: Parámetros tipados contra Inyección SQL (para asegurar nota con la Lic. Faviola)
                    comando.Parameters.AddWithValue("@correo", correoInput);
                    comando.Parameters.AddWithValue("@pass", contraseniaInput);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            // 4. Si las credenciales coinciden, guardamos variables de sesión global en el navegador
                            Session["UsuarioID"] = lector["id_usuario"];
                            Session["NombreUsuario"] = lector["nombre"].ToString();
                            string rolObtenido = lector["rol"].ToString();

                            // 5. ¡Obligatorio! Cerramos el lector de flujos de datos antes de salir
                            lector.Close();
                            conector.CerrarConexion(); // Usamos tu método exacto para apagar la conexión

                            // 6. Redirección automática de páginas según el rol del alcance de tu proyecto
                            if (rolObtenido.Equals("Administrador", StringComparison.OrdinalIgnoreCase) || rolObtenido.Equals("admin", StringComparison.OrdinalIgnoreCase))
                            {
                                Response.Redirect("DashboardAdmin.aspx");
                            }
                            else
                            {
                                Response.Redirect("ReservasCliente.aspx");
                            }
                        }
                        else
                        {
                            lblMensajeError.Text = "El correo electrónico o la contraseña son incorrectos.";
                            lblMensajeError.Visible = true;

                            lector.Close();
                            conector.CerrarConexion(); // Garantizamos cerrar la sesión en fallos
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Captura fallos de credenciales de MySQL root, o si tu servidor local de Workbench está apagado
                lblMensajeError.Text = "Error en la autenticación: " + ex.Message;
                lblMensajeError.Visible = true;
            }
        }
    }
}