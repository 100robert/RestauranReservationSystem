using System;
using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para crear una nueva reserva
    /// </summary>
    public class ReservaCreateDto : IValidatableObject
    {
        [Required(ErrorMessage = "El cliente es requerido")] 
        [Display(Name = "Cliente")] 
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "La mesa es requerida")] 
        [Display(Name = "Mesa")] 
        public int MesaId { get; set; }

        [Required(ErrorMessage = "La fecha de reserva es requerida")] 
        [DataType(DataType.Date)] 
        [Display(Name = "Fecha de Reserva")] 
        public DateTime FechaReserva { get; set; }

        [Required(ErrorMessage = "La hora de reserva es requerida")] 
        [DataType(DataType.Time)] 
        [Display(Name = "Hora de Reserva")] 
        public TimeSpan HoraReserva { get; set; }

        [Required(ErrorMessage = "El número de personas es requerido")] 
        [Range(1,20, ErrorMessage = "El número de personas debe estar entre 1 y 20")] 
        [Display(Name = "Número de Personas")] 
        public int NumeroPersonas { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder 500 caracteres")] 
        [Display(Name = "Observaciones")] 
        public string Observaciones { get; set; }

        /// <summary>
        /// Validaciones personalizadas adicionales
        /// </summary>
        public System.Collections.Generic.IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Validar que la fecha sea hoy o futura
            if (FechaReserva.Date < DateTime.Now.Date)
            {
                yield return new ValidationResult(
                    "La fecha de reserva debe ser hoy o en el futuro",
                    new[] { nameof(FechaReserva) });
            }

            // Validar que el número de personas sea mayor a 0
            if (NumeroPersonas <= 0)
            {
                yield return new ValidationResult(
                    "El número de personas debe ser mayor a cero",
                    new[] { nameof(NumeroPersonas) });
            }

            // Validar que se haya seleccionado una mesa
            if (MesaId <= 0)
            {
                yield return new ValidationResult(
                    "Debe seleccionar una mesa disponible",
                    new[] { nameof(MesaId) });
            }
        }
    }
}
