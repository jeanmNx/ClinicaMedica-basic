using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace clinica.Pages.Consultas
{
    public class IndexModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public IndexModel(ClinicaService clinica) => _clinica = clinica;

        public IReadOnlyList<Consulta> Consultas { get; private set; } = new List<Consulta>();

        // Filtro opcional por paciente
        public string? CodigoPaciente { get; private set; }

        public void OnGet(string? codigoPaciente = null)
        {
            CodigoPaciente = codigoPaciente?.ToUpper();

            Consultas = string.IsNullOrWhiteSpace(codigoPaciente)
                ? _clinica.ObtenerConsultas()
                : _clinica.ObtenerConsultasPorPaciente(codigoPaciente);
        }
    }
}
