using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;
using TurnosConsultorioMedico.Services.Interfaces;

namespace TurnosConsultorioMedico.Services.Implementations
{
    public class TurnoService : ITurnoService
    {
        ITurnoRepository _repo;
        public TurnoService(ITurnoRepository r)
        {
            _repo = r;
        }
        public async Task<bool?> CreateTurno(CreateTurnoDTO t)
        {
            if (string.IsNullOrEmpty(t.Paciente))
                return false;
            if (t.detalle.Count <= 0)
                return false;


            TTurno turno = CreateTurnoDTO.DtoToTurno(t);
            return await _repo.CreateTurno(turno);
        }

        public async Task<int> GetCantidadTurno(string? fecha, string? hora, int? matricula)
        {
            return await _repo.GetCantidadTurnos(fecha, hora, matricula);
        }
    }
}
