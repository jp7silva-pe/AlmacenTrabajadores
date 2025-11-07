using System;
using System.ComponentModel.DataAnnotations;

namespace AlmacenTrabajadores.Entities
{
    public class Trabajador
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Nombres { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Apellidos { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string TipoDocumento { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required, StringLength(1)]
        public string Sexo { get; set; } = "M"; // "M" o "F"

        public DateTime? FechaNacimiento { get; set; }

        [MaxLength(200)]
        public string? Foto { get; set; }

        [MaxLength(300)]
        public string? Direccion { get; set; }
    
    }
}
