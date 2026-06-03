namespace FODUN.Entities
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        public string NroDocumento { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Celular { get; set; }
        public string DireccionEmail { get; set; }
        public string? Departamento { get; set; }
        public string? Municipio { get; set; }
        public string? Barrio { get; set; }
        public string? DireccionResidencia { get; set; }
        public string? TelefonoResidencia { get; set; }
        public string Clave { get; set; }
        public string? PreguntaSecreta { get; set; }
        public string? RespuestaSecreta { get; set; }
        public bool AutorizaCorreo { get; set; }
        public bool AutorizaCelular { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public string? TokenRecuperacion { get; set; }
        public DateTime? TokenExpiracion { get; set; }
    }
}