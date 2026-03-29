using clinica.Models;
using clinica.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace clinica.Pages;

public class IndexModel : PageModel
{
    private readonly ClinicaService _clinica;

    public IndexModel(ClinicaService clinica) => _clinica = clinica;

    public int TotalPacientes { get; private set; }
    public int TotalMedicos { get; private set; }
    public int TotalConsultas { get; private set; }
    public int ConsultasHoy { get; private set; }

    // Últimas consultas para el panel de actividad reciente
    public IReadOnlyList<Consulta> UltimasConsultas { get; private set; } = new List<Consulta>();

    // Lista de personas (polimorfismo demostrado en la vista)
    public IEnumerable<Persona> TodasLasPersonas { get; private set; } = Enumerable.Empty<Persona>();

    public void OnGet()
    {
        TotalPacientes  = _clinica.TotalPacientes;
        TotalMedicos    = _clinica.TotalMedicos;
        TotalConsultas  = _clinica.TotalConsultas;
        ConsultasHoy    = _clinica.ConsultasHoy;

        UltimasConsultas = _clinica.ObtenerConsultas().Take(5).ToList().AsReadOnly();

        // Polimorfismo: mezclamos Pacientes y Médicos en una lista de Persona
        var personas = new List<Persona>();
        personas.AddRange(_clinica.ObtenerPacientes());
        personas.AddRange(_clinica.ObtenerMedicos());
        TodasLasPersonas = personas;
    }
}

