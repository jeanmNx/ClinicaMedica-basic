using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace clinica.Pages.Medicos
{
    public class RegistrarModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public RegistrarModel(ClinicaService clinica) => _clinica = clinica;

        [BindProperty]
        public MedicoInputModel Input { get; set; } = new();

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }

        // Lista de especialidades para el select
        public IEnumerable<(Especialidad valor, string nombre)> Especialidades =>
            EspecialidadHelper.ObtenerTodas();

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                var medico = new Medico
                {
                    CodigoMedico = Input.CodigoMedico,
                    NumeroColegiado = Input.NumeroColegiado,
                    Especialidad = Input.Especialidad,
                    Edad = Input.Edad,
                    Telefono = Input.Telefono,
                    Correo = Input.Correo,
                    Disponible = Input.Disponible
                };
                medico.Nombre = Input.Nombre;
                medico.Apellido = Input.Apellido;

                var (exito, mensaje) = _clinica.RegistrarMedico(medico);

                if (exito)
                {
                    MensajeExito = mensaje;
                    Input = new MedicoInputModel();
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

    public class MedicoInputModel
    {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [Display(Name = "Código del Médico")]
        public string CodigoMedico { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(22, 80, ErrorMessage = "La edad debe estar entre 22 y 80 años.")]
        [Display(Name = "Edad")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de colegiado es obligatorio.")]
        [MinLength(4, ErrorMessage = "El colegiado debe tener al menos 4 caracteres.")]
        [Display(Name = "Número de Colegiado")]
        public string NumeroColegiado { get; set; } = string.Empty;

        [Display(Name = "Especialidad")]
        public Especialidad Especialidad { get; set; } = Especialidad.MedicinaGeneral;

        [Display(Name = "Disponible")]
        public bool Disponible { get; set; } = true;
    }
}
