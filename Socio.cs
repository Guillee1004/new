using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelos
{
    public class Socio
    {
        public int idSocio { get; set; }
        public string? dni { get; set; }
        public string? nombres { get; set; }
        public string? apPat { get; set; }
        public string? apMat { get; set; }
        public string? genero { get; set; }    
        public DateOnly fechaNac { get; set; }
        public bool estado { get; set; }     

        public int idTipoSocio { get; set; }    

        
        public string? NombreTipo { get; set; }

        public string EstadoTexto
        {
            get { return estado ? "Activo" : "Inactivo"; }
        }
    }
}
