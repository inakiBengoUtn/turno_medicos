using Microsoft.EntityFrameworkCore;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;

namespace TurnosConsultorioMedico.Repositories.Implementations
{
    public class MedicoRepository : IMedicoRepository
    {
        private readonly TurnosContext _context;
        public MedicoRepository(TurnosContext context)
        {
            _context = context;
        }

        public async Task<List<TMedico>> GetAllMedicos()
        {
            return await _context.TMedicos.ToListAsync();
        }
    }
}
