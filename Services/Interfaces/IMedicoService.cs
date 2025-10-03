using TurnosConsultorioMedico.DTOs;

namespace TurnosConsultorioMedico.Services.Interfaces
{
    public interface IMedicoService
    {
        Task<List<MedicoDTO>> GetAllMedicos();
    }
}
