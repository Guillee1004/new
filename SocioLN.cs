using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class SocioLN
    {
        private readonly SocioAD ad = new SocioAD();

        public List<Socio> listado()
        {
            return ad.listado();
        }

        public void agregar(Socio obj)
        {
            if (string.IsNullOrEmpty(obj.dni) || obj.dni.Length != 8)
                throw new Exception("El DNI debe tener 8 dígitos exactos.");

            if (string.IsNullOrEmpty(obj.nombres) || string.IsNullOrEmpty(obj.apPat))
                throw new Exception("Nombres y Apellido Paterno son obligatorios.");

            ad.agregar(obj);
        }

        public void modificar(Socio obj)
        {
            if (string.IsNullOrEmpty(obj.dni) || obj.dni.Length != 8)
                throw new Exception("El DNI debe tener 8 dígitos exactos.");

            ad.modificar(obj);
        }

        public Socio busqueda(string dni)
        {
                
            Socio? dato = listado()
                .FirstOrDefault(x => x.dni == dni);

            if (dato == null)
            {
                throw new Exception("No se encontro el numero de DNI");
            }
            
            return dato;
        }
    }
}
