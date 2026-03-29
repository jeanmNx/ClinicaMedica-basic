using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace clinica.Pages.Pacientes
{
    public class BuscarModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public BuscarModel(ClinicaService clinica) => _clinica = clinica;

        [BindProperty(SupportsGet = true)]
        public string? Codigo { get; set; }

        public Paciente? PacienteEncontrado { get; private set; }
        public IReadOnlyList<Consulta> HistorialConsultas { get; private set; } = new List<Consulta>();
        public bool BusquedaRealizada { get; private set; }

        public void OnGet()
        {
            if (!string.IsNullOrWhiteSpace(Codigo))
            {
                BusquedaRealizada = true;
                PacienteEncontrado = _clinica.BuscarPacientePorCodigo(Codigo);

                if (PacienteEncontrado is not null)
                    HistorialConsultas = _clinica.ObtenerConsultasPorPaciente(Codigo);
            }
        }
    }
}
