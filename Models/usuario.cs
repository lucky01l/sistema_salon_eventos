using System;

namespace WebApplication3.Models
{
    public class Usuario
    {
        // Atributos encapsulados con propiedades automáticas (Getters y Setters)
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string CorreoElectronico { get; set; }
        public string Contrasena { get; set; }
        public string Telefono { get; set; }
        public string Rol { get; set; }
    }
}