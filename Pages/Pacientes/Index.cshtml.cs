using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace clinica.Pages.Pacientes
{
    public class IndexModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public IndexModel(ClinicaService clinica) => _clinica = clinica;

        public IReadOnlyList<Paciente> Pacientes { get; private set; } = new List<Paciente>();

        public void OnGet()
        {
            Pacientes = _clinica.ObtenerPacientes();
        }
    }
}
