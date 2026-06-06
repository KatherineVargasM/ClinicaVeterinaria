using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class CitaMedicaModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha y hora son obligatorias")]
        public DateTime FechaHora { get; set; }

        [Required(ErrorMessage = "El motivo de la consulta es obligatorio")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
        public string MotivoConsulta { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una mascota")]
        public int MascotaModelId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un veterinario")]
        public int VeterinarioModelId { get; set; }

        public MascotaModel MascotaModel { get; set; }
        public VeterinarioModel VeterinarioModel { get; set; }
        public List<TratamientoModel> Tratamientos { get; set; }
    }
}