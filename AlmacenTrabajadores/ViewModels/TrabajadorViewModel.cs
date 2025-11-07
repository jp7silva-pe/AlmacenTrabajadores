using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AlmacenTrabajadores.ViewModels
{
    public class TrabajadorViewModel
    {
        public int Id { get; set; }
        [Required, StringLength(150)] public string Nombres { get; set; } = "";
        [Required, StringLength(150)] public string Apellidos { get; set; } = "";
        [Required, StringLength(50)] public string TipoDocumento { get; set; } = "";
        [Required, StringLength(50)] public string NumeroDocumento { get; set; } = "";
        [Required, RegularExpression("M|F")] public string Sexo { get; set; } = "M";
        [DataType(DataType.Date)] public DateTime? FechaNacimiento { get; set; }
        public IFormFile? FotoFile { get; set; }
        public string? Foto { get; set; }
        [StringLength(300)] public string? Direccion { get; set; }
    }
}
