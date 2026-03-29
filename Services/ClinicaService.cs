using clinica.Models;

namespace clinica.Services
{
    /// <summary>
    /// Servicio singleton que gestiona los datos en memoria del sistema de clínica.
    /// Actúa como capa de lógica de negocio entre las páginas y los modelos.
    /// </summary>
    public class ClinicaService
    {
        // ── Almacenes en memoria ──────────────────────────────────────────────
        private readonly List<Paciente> _pacientes = new();
        private readonly List<Medico> _medicos = new();
        private readonly List<Consulta> _consultas = new();
        private int _nextConsultaId = 1;

        public ClinicaService()
        {
            SeedDatosEjemplo();
        }

        // ── PACIENTES ─────────────────────────────────────────────────────────

        public IReadOnlyList<Paciente> ObtenerPacientes() =>
            _pacientes.AsReadOnly();

        public Paciente? BuscarPacientePorCodigo(string codigo) =>
            _pacientes.FirstOrDefault(p =>
                p.Codigo.Equals(codigo.Trim().ToUpper(), StringComparison.OrdinalIgnoreCase));

        public (bool exito, string mensaje) RegistrarPaciente(Paciente paciente)
        {
            if (_pacientes.Any(p => p.Codigo == paciente.Codigo))
                return (false, $"Ya existe un paciente con el código '{paciente.Codigo}'.");

            if (_pacientes.Any(p => p.Expediente == paciente.Expediente))
                return (false, $"Ya existe un paciente con el expediente '{paciente.Expediente}'.");

            _pacientes.Add(paciente);
            return (true, $"Paciente '{paciente.NombreCompleto}' registrado exitosamente.");
        }

        public bool EliminarPaciente(string codigo)
        {
            var paciente = BuscarPacientePorCodigo(codigo);
            if (paciente is null) return false;
            _pacientes.Remove(paciente);
            return true;
        }

        // ── MÉDICOS ───────────────────────────────────────────────────────────

        public IReadOnlyList<Medico> ObtenerMedicos() =>
            _medicos.AsReadOnly();

        public IReadOnlyList<Medico> ObtenerMedicosPorEspecialidad(Especialidad especialidad) =>
            _medicos.Where(m => m.Especialidad == especialidad).ToList().AsReadOnly();

        public Medico? BuscarMedicoPorCodigo(string codigo) =>
            _medicos.FirstOrDefault(m =>
                m.CodigoMedico.Equals(codigo.Trim().ToUpper(), StringComparison.OrdinalIgnoreCase));

        public (bool exito, string mensaje) RegistrarMedico(Medico medico)
        {
            if (_medicos.Any(m => m.CodigoMedico == medico.CodigoMedico))
                return (false, $"Ya existe un médico con el código '{medico.CodigoMedico}'.");

            if (_medicos.Any(m => m.NumeroColegiado == medico.NumeroColegiado))
                return (false, $"Ya existe un médico con el colegiado '{medico.NumeroColegiado}'.");

            _medicos.Add(medico);
            return (true, $"Médico 'Dr(a). {medico.NombreCompleto}' registrado exitosamente.");
        }

        // ── CONSULTAS ─────────────────────────────────────────────────────────

        public IReadOnlyList<Consulta> ObtenerConsultas() =>
            _consultas.OrderByDescending(c => c.FechaConsulta).ToList().AsReadOnly();

        public IReadOnlyList<Consulta> ObtenerConsultasPorPaciente(string codigoPaciente) =>
            _consultas
                .Where(c => c.Paciente.Codigo == codigoPaciente.ToUpper())
                .OrderByDescending(c => c.FechaConsulta)
                .ToList()
                .AsReadOnly();

        public (bool exito, string mensaje) AgendarConsulta(
            string codigoPaciente, string codigoMedico,
            DateTime fecha, string motivo)
        {
            var paciente = BuscarPacientePorCodigo(codigoPaciente);
            if (paciente is null)
                return (false, $"No se encontró el paciente con código '{codigoPaciente}'.");

            var medico = BuscarMedicoPorCodigo(codigoMedico);
            if (medico is null)
                return (false, $"No se encontró el médico con código '{codigoMedico}'.");

            if (!medico.Disponible)
                return (false, $"El médico Dr(a). {medico.NombreCompleto} no está disponible.");

            if (string.IsNullOrWhiteSpace(motivo))
                return (false, "El motivo de la consulta no puede estar vacío.");

            var consulta = new Consulta
            {
                Id = _nextConsultaId++,
                Paciente = paciente,
                Medico = medico,
                FechaConsulta = fecha,
                Motivo = motivo.Trim(),
                Estado = EstadoConsulta.Programada
            };

            _consultas.Add(consulta);
            return (true, $"Consulta #{consulta.Id} agendada para '{paciente.NombreCompleto}' con Dr(a). {medico.NombreCompleto}.");
        }

        // ── ESTADÍSTICAS ──────────────────────────────────────────────────────

        public int TotalPacientes => _pacientes.Count;
        public int TotalMedicos => _medicos.Count;
        public int TotalConsultas => _consultas.Count;
        public int ConsultasHoy => _consultas.Count(c => c.FechaConsulta.Date == DateTime.Today);

        // ── DATOS DE EJEMPLO ──────────────────────────────────────────────────

        private void SeedDatosEjemplo()
        {
            // Médicos de ejemplo
            var med1 = new Medico
            {
                CodigoMedico = "MED001",
                NumeroColegiado = "COL-1234",
                Especialidad = Especialidad.Cardiologia,
                Edad = 45,
                Telefono = "5555-1001",
                Correo = "garcia@clinica.com",
                Disponible = true
            };
            med1.Nombre = "Carlos";
            med1.Apellido = "García";

            var med2 = new Medico
            {
                CodigoMedico = "MED002",
                NumeroColegiado = "COL-5678",
                Especialidad = Especialidad.Pediatria,
                Edad = 38,
                Telefono = "5555-1002",
                Correo = "lopez@clinica.com",
                Disponible = true
            };
            med2.Nombre = "Ana";
            med2.Apellido = "López";

            var med3 = new Medico
            {
                CodigoMedico = "MED003",
                NumeroColegiado = "COL-9012",
                Especialidad = Especialidad.Neurologia,
                Edad = 52,
                Telefono = "5555-1003",
                Correo = "martinez@clinica.com",
                Disponible = true
            };
            med3.Nombre = "Roberto";
            med3.Apellido = "Martínez";

            _medicos.AddRange(new[] { med1, med2, med3 });

            // Pacientes de ejemplo
            var pac1 = new Paciente
            {
                Codigo = "PAC001",
                Expediente = "EXP-0001",
                Edad = 32,
                Telefono = "5555-2001",
                Correo = "juan.perez@email.com",
                FechaIngreso = DateTime.Now.AddMonths(-3)
            };
            pac1.Nombre = "Juan";
            pac1.Apellido = "Pérez";

            var pac2 = new Paciente
            {
                Codigo = "PAC002",
                Expediente = "EXP-0002",
                Edad = 27,
                Telefono = "5555-2002",
                Correo = "maria.flores@email.com",
                FechaIngreso = DateTime.Now.AddMonths(-1)
            };
            pac2.Nombre = "María";
            pac2.Apellido = "Flores";

            var pac3 = new Paciente
            {
                Codigo = "PAC003",
                Expediente = "EXP-0003",
                Edad = 60,
                Telefono = "5555-2003",
                Correo = "pedro.ramos@email.com",
                FechaIngreso = DateTime.Now.AddDays(-10)
            };
            pac3.Nombre = "Pedro";
            pac3.Apellido = "Ramos";

            _pacientes.AddRange(new[] { pac1, pac2, pac3 });

            // Consultas de ejemplo
            _consultas.Add(new Consulta
            {
                Id = _nextConsultaId++,
                Paciente = pac1,
                Medico = med1,
                FechaConsulta = DateTime.Now.AddDays(-5),
                Motivo = "Dolor en el pecho y fatiga",
                Diagnostico = "Hipertensión leve",
                Tratamiento = "Medicación antihipertensiva y dieta baja en sodio",
                Estado = EstadoConsulta.Completada
            });

            _consultas.Add(new Consulta
            {
                Id = _nextConsultaId++,
                Paciente = pac2,
                Medico = med2,
                FechaConsulta = DateTime.Now.AddDays(-2),
                Motivo = "Fiebre alta en niño de 5 años",
                Diagnostico = "Infección viral aguda",
                Tratamiento = "Reposo, hidratación y antipirético",
                Estado = EstadoConsulta.Completada
            });

            _consultas.Add(new Consulta
            {
                Id = _nextConsultaId++,
                Paciente = pac3,
                Medico = med3,
                FechaConsulta = DateTime.Now.AddHours(2),
                Motivo = "Dolores de cabeza frecuentes y mareos",
                Diagnostico = string.Empty,
                Tratamiento = string.Empty,
                Estado = EstadoConsulta.Programada
            });
        }
    }
}
