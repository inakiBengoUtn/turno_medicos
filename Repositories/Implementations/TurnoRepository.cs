using Microsoft.EntityFrameworkCore;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories.Interfaces;

namespace TurnosConsultorioMedico.Repositories.Implementations
{
    public class TurnoRepository : ITurnoRepository
    {
        TurnosContext _context;
        public TurnoRepository(TurnosContext context)
        {
            _context = context;
        }

        public async Task<bool?> CreateTurno(TTurno turno)
        {
            var horas = turno.TDetallesTurnos.Select(d => d.Hora).ToList();
            var fechas = turno.TDetallesTurnos.Select(d => d.Fecha).ToList();
            var medicos = turno.TDetallesTurnos.Select(d => d.Matricula).ToList();

            var conflictos = _context.TDetallesTurnos
                .Where(d => fechas.Contains(d.Fecha) && horas.Contains(d.Hora) && medicos.Contains(d.Matricula))
                .ToList();

            if (conflictos.Count > 0)
                return null;

                _context.TTurnos.Add(turno);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<int> GetCantidadTurnos(string? fecha = "", string? hora = "", int? matricula = 0)
        {
            var query = _context.TDetallesTurnos.AsQueryable();
        
            if (!string.IsNullOrEmpty(fecha))
            {
                query = query.Where(d => d.Fecha == fecha);
            }
            if (!string.IsNullOrEmpty(hora))
            {
                query = query.Where(d => d.Hora == hora);
            }
            if (matricula.HasValue && matricula.Value != 0)
            {
                query = query.Where(d => d.Matricula == matricula.Value);
            }
            return await query.CountAsync();
        }
    }
}
