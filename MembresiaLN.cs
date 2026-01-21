using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class MembresiaLN
    {
        private readonly membresiaAD ad = new membresiaAD();

        public void Agregar(
            decimal costoMensual,
            DateOnly fechaInicio,
            DateOnly fechaFinal,
            int estado,
            int idSocio,
            int idGestionAccesoClub)
        {
            
            if (fechaFinal < fechaInicio)
                throw new Exception("La fecha final no puede ser menor a la fecha de inicio");

            try
            {
                Membresia membresia = new Membresia
                {
                    costoMensual = costoMensual,
                    fechaInicio = fechaInicio,
                    fechaFinal = fechaFinal,
                    estado = estado,
                    idSocio = idSocio,
                    idgestionAccesoClub = idGestionAccesoClub
                };

                ad.agregar(membresia);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar la membresía: " + ex.Message);
            }
        }
        public decimal costomensual(int idclub, int nivelaccesoclub, int tiposocio)
        {
            return ad.monto(idclub, nivelaccesoclub, tiposocio);
        }
        public List<Membresia> Listar(int idSocio)
        {
            return ad.listar(idSocio);
        }

        public void Modificar(Membresia obj)
        {
            if (obj.fechaFinal < obj.fechaInicio)
                throw new Exception("La fecha final no puede ser menor a la fecha de inicio");

            ad.modificar(obj);
        }
    }
}
