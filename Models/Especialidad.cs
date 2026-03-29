namespace clinica.Models
{
    /// <summary>
    /// Enumeración con las especialidades médicas disponibles en el sistema.
    /// </summary>
    public enum Especialidad
    {
        MedicinaGeneral,
        Pediatria,
        Cardiologia,
        Dermatologia,
        Neurologia,
        Oftalmologia,
        Ortopedia,
        Ginecologia,
        Psiquiatria,
        Radiologia
    }

    /// <summary>
    /// Clase auxiliar para obtener descripciones legibles de las especialidades.
    /// </summary>
    public static class EspecialidadHelper
    {
        private static readonly Dictionary<Especialidad, string> Descripciones = new()
        {
            { Especialidad.MedicinaGeneral,  "Medicina General" },
            { Especialidad.Pediatria,        "Pediatría" },
            { Especialidad.Cardiologia,      "Cardiología" },
            { Especialidad.Dermatologia,     "Dermatología" },
            { Especialidad.Neurologia,       "Neurología" },
            { Especialidad.Oftalmologia,     "Oftalmología" },
            { Especialidad.Ortopedia,        "Ortopedia y Traumatología" },
            { Especialidad.Ginecologia,      "Ginecología y Obstetricia" },
            { Especialidad.Psiquiatria,      "Psiquiatría" },
            { Especialidad.Radiologia,       "Radiología e Imagen" }
        };

        public static string ObtenerDescripcion(Especialidad esp) =>
            Descripciones.TryGetValue(esp, out var desc) ? desc : esp.ToString();

        public static IEnumerable<(Especialidad valor, string nombre)> ObtenerTodas() =>
            Descripciones.Select(kv => (kv.Key, kv.Value));
    }
}
