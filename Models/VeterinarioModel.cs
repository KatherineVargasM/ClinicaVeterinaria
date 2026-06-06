using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVeterinaria.Models
{
    public class VeterinarioModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "La especialidad es obligatoria")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        public string Especialidad { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [StringLength(15)]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El turno es obligatorio")]
        [StringLength(20)]
        public string Turno { get; set; }

        public List<CitaMedicaModel> CitasMedicas { get; set; }
    }
}