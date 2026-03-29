namespace clinica.Models
{
    /// <summary>
    /// Clase Paciente: hereda de Persona y agrega datos propios del rol de paciente.
    /// Demuestra herencia y encapsulación (validación de expediente y código).
    /// </summary>
    public class Paciente : Persona
    {
        // ── Campos privados ───────────────────────────────────────────────────
        private string _codigo = string.Empty;
        private string _expediente = string.Empty;

        // ── Propiedades con validación ────────────────────────────────────────
        public string Codigo
        {
            get => _codigo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código del paciente no puede estar vacío.");
                if (value.Length < 3 || value.Length > 20)
                    throw new ArgumentException("El código debe tener entre 3 y 20 caracteres.");
                _codigo = value.Trim().ToUpper();
            }
        }

        public string Expediente
        {
            get => _expediente;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de expediente no puede estar vacío.");
                _expediente = value.Trim().ToUpper();
            }
        }

        public DateTime FechaIngreso { get; set; } = DateTime.Now;
        public string Diagnostico { get; set; } = string.Empty;

        // ── Polimorfismo: implementación concreta de MostrarInfo ──────────────
        public override string MostrarInfo() =>
            $"[PACIENTE] {NombreCompleto} | Código: {_codigo} | " +
            $"Expediente: {_expediente} | Edad: {Edad} años | Tel: {Telefono}";

        public override string ObtenerTipo() => "Paciente";
    }
}
