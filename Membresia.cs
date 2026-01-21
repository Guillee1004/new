using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelos
{
     public class Membresia
    {
        public int idMembresia { get; set; }
        public decimal costoMensual { get; set; }
        public DateOnly fechaInicio { get; set; }
        public DateOnly fechaFinal {  get; set; }
        public int estado {  get; set; }
        public int idSocio { get; set; }
        public int idgestionAccesoClub { get; set; }

        public string? NombreNivel { get; set; }
        public string EstadoTexto
        {
            get { return estado == 1 ? "Activo" : "Inactivo"; }
        }
    }
}
