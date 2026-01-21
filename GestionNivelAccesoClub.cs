using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelos
{
    public class GestionNivelAccesoClub
    {

        public int IDaccesoclub {  get; set; }
        public decimal Costo { get; set; }
        public bool vigencia { get; set; }
        public int idClub { get; set; }
        public int idNivelAcceso { get; set; }
        public string? descripcionAcceso { get; set; }
        public string vigenciaDescripcion
        {
            get
            {
                return vigencia == true ? "vigente" : "no vigente";
            }
        }



    }
}
