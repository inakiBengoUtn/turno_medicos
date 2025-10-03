using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories.Interfaces
{
    public interface IMedicoRepository
    {
        Task<List<TMedico>> GetAllMedicos();
    }
}
