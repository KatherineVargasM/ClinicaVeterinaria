using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVeterinaria.Models
{
    public class TratamientoModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El medicamento es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string MedicamentoRecetado { get; set; }

        [Required(ErrorMessage = "La dosis es obligatoria")]
        [StringLength(100)]
        public string DosisDiaria { get; set; }

        [Required(ErrorMessage = "El costo es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 10000.00, ErrorMessage = "El costo debe ser mayor a 0")]
        public decimal Costo { get; set; }

        [Required(ErrorMessage = "Debe asignar el tratamiento a una cita")]
        public int CitaMedicaModelId { get; set; }

        public CitaMedicaModel CitaMedicaModel { get; set; }
    }
}