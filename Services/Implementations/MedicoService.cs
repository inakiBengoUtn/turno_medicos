using TurnosConsultorioMedico.DTOs;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;
using TurnosConsultorioMedico.Services.Interfaces;

namespace TurnosConsultorioMedico.Services.Implementations
{
    public class MedicoService : IMedicoService
    {
        IMedicoRepository _repo;
        public MedicoService(IMedicoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<MedicoDTO>> GetAllMedicos()
        {
            List<TMedico> medicos = await _repo.GetAllMedicos();
            var lst = new List<MedicoDTO>();

            if (medicos == null || medicos.Count == 0)
                return lst;

            foreach (TMedico medico in medicos)
            {
                lst.Add(MedicoDTO.MedicoToDTO(medico));
            }

            return lst;
        }
    }
}
