using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace clinica.Pages.Medicos
{
    public class EspecialidadesModel : PageModel
    {
        private readonly ClinicaService _clinica;

        public EspecialidadesModel(ClinicaService clinica) => _clinica = clinica;

        public IEnumerable<(Especialidad valor, string nombre)> Especialidades { get; private set; } =
            Enumerable.Empty<(Especialidad, string)>();

        public Dictionary<Especialidad, int> ContadorPorEspecialidad { get; private set; } = new();

        public void OnGet()
        {
            Especialidades = EspecialidadHelper.ObtenerTodas();

            foreach (var (valor, _) in Especialidades)
            {
                ContadorPorEspecialidad[valor] = _clinica.ObtenerMedicosPorEspecialidad(valor).Count;
            }
        }
    }
}
