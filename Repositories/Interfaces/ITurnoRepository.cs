using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories.Interfaces
{
    public interface ITurnoRepository
    {
        Task<bool?> CreateTurno(TTurno turno);

        Task<int> GetCantidadTurnos(string? fecha, string? hora, int? matricula);
    }
}
