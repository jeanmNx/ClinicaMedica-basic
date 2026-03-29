namespace clinica.Models
{
    /// <summary>
    /// Clase abstracta que representa la base de toda persona en el sistema.
    /// Aplica abstracción y encapsulación: los datos se validan internamente.
    /// </summary>
    public abstract class Persona
    {
        // ── Campos privados (encapsulación) ──────────────────────────────────
        private string _nombre = string.Empty;
        private string _apellido = string.Empty;
        private int _edad;
        private string _telefono = string.Empty;
        private string _correo = string.Empty;

        // ── Propiedades con validación ────────────────────────────────────────
        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                if (value.Length < 2 || value.Length > 50)
                    throw new ArgumentException("El nombre debe tener entre 2 y 50 caracteres.");
                _nombre = value.Trim();
            }
        }

        public string Apellido
        {
            get => _apellido;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El apellido no puede estar vacío.");
                if (value.Length < 2 || value.Length > 50)
                    throw new ArgumentException("El apellido debe tener entre 2 y 50 caracteres.");
                _apellido = value.Trim();
            }
        }

        public int Edad
        {
            get => _edad;
            set
            {
                if (value < 0 || value > 120)
                    throw new ArgumentException("La edad debe estar entre 0 y 120 años.");
                _edad = value;
            }
        }

        public string Telefono
        {
            get => _telefono;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El teléfono no puede estar vacío.");
                _telefono = value.Trim();
            }
        }

        public string Correo
        {
            get => _correo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El correo no puede estar vacío.");
                if (!value.Contains('@'))
                    throw new ArgumentException("El correo electrónico no es válido.");
                _correo = value.Trim().ToLower();
            }
        }

        public string NombreCompleto => $"{_nombre} {_apellido}";

        // ── Método abstracto (polimorfismo) ───────────────────────────────────
        /// <summary>
        /// Cada subclase debe implementar su propia presentación de información.
        /// Esto permite polimorfismo: el mismo método actúa diferente según el tipo.
        /// </summary>
        public abstract string MostrarInfo();

        /// <summary>
        /// Método virtual: comportamiento base compartido, sobreescribible.
        /// </summary>
        public virtual string ObtenerTipo() => "Persona";
    }
}
