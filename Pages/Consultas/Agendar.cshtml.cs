using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace clinica.Pages.Consultas
{
    public class AgendarModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public AgendarModel(ClinicaService clinica) => _clinica = clinica;

        [BindProperty]
        public ConsultaInputModel Input { get; set; } = new();

        public IReadOnlyList<Paciente> Pacientes { get; private set; } = new List<Paciente>();
        public IReadOnlyList<Medico> Medicos { get; private set; } = new List<Medico>();

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }

        public void OnGet(string? codigoPaciente = null, string? codigoMedico = null)
        {
            CargarListas();
            if (!string.IsNullOrWhiteSpace(codigoPaciente))
                Input.CodigoPaciente = codigoPaciente.ToUpper();
            if (!string.IsNullOrWhiteSpace(codigoMedico))
                Input.CodigoMedico = codigoMedico.ToUpper();

            Input.FechaConsulta = DateTime.Now.AddHours(1);
        }

        public IActionResult OnPost()
        {
            CargarListas();

            if (!ModelState.IsValid)
                return Page();

            var (exito, mensaje) = _clinica.AgendarConsulta(
                Input.CodigoPaciente,
                Input.CodigoMedico,
                Input.FechaConsulta,
                Input.Motivo
            );

            if (exito)
            {
                MensajeExito = mensaje;
                Input = new ConsultaInputModel { FechaConsulta = DateTime.Now.AddHours(1) };
                ModelState.Clear();
            }
            else
            {
                MensajeError = mensaje;
            }

            return Page();
        }

        private void CargarListas()
        {
            Pacientes = _clinica.ObtenerPacientes();
            Medicos = _clinica.ObtenerMedicos().Where(m => m.Disponible).ToList().AsReadOnly();
        }
    }

    public class ConsultaInputModel
    {
        [Required(ErrorMessage = "Debe seleccionar un paciente.")]
        [Display(Name = "Código del Paciente")]
        public string CodigoPaciente { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un médico.")]
        [Display(Name = "Código del Médico")]
        public string CodigoMedico { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de la consulta es obligatoria.")]
        [Display(Name = "Fecha y Hora de la Consulta")]
        public DateTime FechaConsulta { get; set; } = DateTime.Now.AddHours(1);

        [Required(ErrorMessage = "El motivo de la consulta es obligatorio.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "El motivo debe tener entre 5 y 300 caracteres.")]
        [Display(Name = "Motivo de la Consulta")]
        public string Motivo { get; set; } = string.Empty;
    }
}
