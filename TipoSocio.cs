using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelos
{
    public class TipoSocio
    {
        public int idTipoSocio { get; set; }
        public string? descripcion { get; set; }
        public decimal descuento { get; set; }
        public bool vigencia { get; set; }

        public string vigenciaDescripcion
        {
            get
            {
                return vigencia == true ? "vigente" : "no vigente";
            }
        }
    }
}
