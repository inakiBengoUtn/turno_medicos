using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.DTOs
{
    public class MedicoDTO
    {
        public int Matricula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; } 
        public string Especialidad { get; set; }

        public static MedicoDTO MedicoToDTO(TMedico m)
        {
            var mdto = new MedicoDTO();
            mdto.Matricula = m.Matricula;
            mdto.Nombre = m.Nombre;
            mdto.Apellido = m.Apellido;
            mdto.Especialidad = m.Especialidad;

            return mdto;
        } 
    }
}
