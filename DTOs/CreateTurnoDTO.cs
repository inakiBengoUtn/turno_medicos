using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.DTOs
{
    public class CreateTurnoDTO
    {
        public string Paciente { get; set; }
        public string Estado { get; set; }
        public List<CreateDetalleDTO> detalle { get; set; }

        public static TTurno DtoToTurno(CreateTurnoDTO t)
        {
            var turno = new TTurno
            {
                Paciente = t.Paciente,
                Estado = t.Estado,
                TDetallesTurnos = new List<TDetallesTurno>()
            };
            foreach (var d in t.detalle)
            {
                turno.TDetallesTurnos.Add( CreateDetalleDTO.DtoToTDetalle(d) );
            }
            return turno;
        }
    }
}
