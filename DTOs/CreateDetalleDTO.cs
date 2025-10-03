using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.DTOs
{
    public class CreateDetalleDTO
    {
        public int Matricula { get; set; }
        public string? MotivoConsulta { get; set; }
        public string Fecha { get; set; } = null!;
        public string Hora { get; set; } = null!;

        public static TDetallesTurno DtoToTDetalle (CreateDetalleDTO d)
        {
            return new TDetallesTurno
            {
                Matricula = d.Matricula,
                MotivoConsulta = d.MotivoConsulta,
                Fecha = d.Fecha,
                Hora = d.Hora
            };
        }
    }
}
