using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace clinica.Pages.Pacientes
{
    public class RegistrarModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public RegistrarModel(ClinicaService clinica) => _clinica = clinica;

        [BindProperty]
        public PacienteInputModel Input { get; set; } = new();

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                var paciente = new Paciente
                {
                    Codigo = Input.Codigo,
                    Expediente = Input.Expediente,
                    Edad = Input.Edad,
                    Telefono = Input.Telefono,
                    Correo = Input.Correo,
                    FechaIngreso = DateTime.Now,
                    Diagnostico = Input.Diagnostico ?? string.Empty
                };
                paciente.Nombre = Input.Nombre;
                paciente.Apellido = Input.Apellido;

                var (exito, mensaje) = _clinica.RegistrarPaciente(paciente);

                if (exito)
                {
                    MensajeExito = mensaje;
                    Input = new PacienteInputModel();
                    ModelState.Clear();
                }
                else
                {
                    MensajeError = mensaje;
                }
            }
            catch (ArgumentException ex)
            {
                MensajeError = ex.Message;
            }

            return Page();
        }
    }

    public class PacienteInputModel
    {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El código debe tener entre 3 y 20 caracteres.")]
        [Display(Name = "Código del Paciente")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 50 caracteres.")]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(0, 120, ErrorMessage = "La edad debe estar entre 0 y 120 años.")]
        [Display(Name = "Edad")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de expediente es obligatorio.")]
        [Display(Name = "Número de Expediente")]
        public string Expediente { get; set; } = string.Empty;

        [Display(Name = "Diagnóstico Previo (opcional)")]
        public string? Diagnostico { get; set; }
    }
}
