namespace clinica.Models
{
    /// <summary>
    /// Representa una consulta médica entre un paciente y un médico.
    /// </summary>
    public class Consulta
    {
        public int Id { get; set; }
        public Paciente Paciente { get; set; } = null!;
        public Medico Medico { get; set; } = null!;
        public DateTime FechaConsulta { get; set; } = DateTime.Now;
        public string Motivo { get; set; } = string.Empty;
        public string Diagnostico { get; set; } = string.Empty;
        public string Tratamiento { get; set; } = string.Empty;
        public EstadoConsulta Estado { get; set; } = EstadoConsulta.Programada;

        public string ResumenConsulta =>
            $"Consulta #{Id} | {FechaConsulta:dd/MM/yyyy HH:mm} | " +
            $"Paciente: {Paciente?.NombreCompleto} | " +
            $"Dr(a). {Medico?.NombreCompleto} ({Medico?.EspecialidadNombre}) | " +
            $"Estado: {Estado}";
    }

    public enum EstadoConsulta
    {
        Programada,
        EnCurso,
        Completada,
        Cancelada
    }
}
