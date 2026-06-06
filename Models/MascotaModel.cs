using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class MascotaModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la mascota es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        public string NombreMascota { get; set; }

        [Required(ErrorMessage = "La raza es obligatoria")]
        [StringLength(50)]
        public string Raza { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria")]
        [Range(0, 300, ErrorMessage = "La edad debe estar entre 0 y 300 meses")]
        public int EdadMeses { get; set; }

        [Required(ErrorMessage = "Debe asignar un propietario")]
        public int? PropietarioModelId { get; set; }

        public PropietarioModel PropietarioModel { get; set; }
        public List<CitaMedicaModel> CitasMedicas { get; set; }
    }
}