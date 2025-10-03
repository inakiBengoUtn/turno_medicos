using TurnosConsultorioMedico.DTOs;

namespace TurnosConsultorioMedico.Services.Interfaces
{
    public interface ITurnoService
    {
        Task<bool?> CreateTurno(CreateTurnoDTO t);

        Task<int> GetCantidadTurno(string? fecha, string? hora, int? matricula);
    }
}
