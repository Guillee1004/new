using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelos
{
    public class TiporegistroClub
    {
        public int idRegistroClub { get; set; }
        public string? descripcion { get; set; }
        public string? ubicacion { get; set; }
        public string? telefono { get; set; }
        public decimal costoInscripcion { get; set; }
        public int estado { get; set; }
        public int idtipoclub { get; set; }

    }
}
