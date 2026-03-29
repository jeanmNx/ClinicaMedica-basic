using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace clinica.Pages.Medicos
{
    public class IndexModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public IndexModel(ClinicaService clinica) => _clinica = clinica;

        public IReadOnlyList<Medico> Medicos { get; private set; } = new List<Medico>();

        public void OnGet()
        {
            Medicos = _clinica.ObtenerMedicos();
        }
    }
}
