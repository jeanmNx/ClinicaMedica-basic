namespace clinica.Models
{
    /// <summary>
    /// Clase Medico: hereda de Persona y agrega datos propios del rol médico.
    /// Demuestra herencia, encapsulación (validación de colegiado y especialidad)
    /// y polimorfismo (su MostrarInfo es distinta a la de Paciente).
    /// </summary>
    public class Medico : Persona
    {
        // ── Campos privados ───────────────────────────────────────────────────
        private string _codigoMedico = string.Empty;
        private string _numeroColegiado = string.Empty;

        // ── Propiedades con validación ────────────────────────────────────────
        public string CodigoMedico
        {
            get => _codigoMedico;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código del médico no puede estar vacío.");
                _codigoMedico = value.Trim().ToUpper();
            }
        }

        public string NumeroColegiado
        {
            get => _numeroColegiado;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de colegiado no puede estar vacío.");
                if (value.Length < 4)
                    throw new ArgumentException("El número de colegiado debe tener al menos 4 caracteres.");
                _numeroColegiado = value.Trim().ToUpper();
            }
        }

        public Especialidad Especialidad { get; set; } = Especialidad.MedicinaGeneral;
        public string EspecialidadNombre => EspecialidadHelper.ObtenerDescripcion(Especialidad);

        public bool Disponible { get; set; } = true;

        // ── Polimorfismo: implementación concreta de MostrarInfo ──────────────
        public override string MostrarInfo() =>
            $"[MÉDICO] Dr(a). {NombreCompleto} | Código: {_codigoMedico} | " +
            $"Colegiado: {_numeroColegiado} | Especialidad: {EspecialidadNombre} | " +
            $"Edad: {Edad} años | Disponible: {(Disponible ? "Sí" : "No")}";

        public override string ObtenerTipo() => "Médico";
    }
}
