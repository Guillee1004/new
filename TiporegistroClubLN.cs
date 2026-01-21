using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class TiporegistroClubLN
    {
        private readonly TiporegistroClubAD tiporegistroclubAD;

        public TiporegistroClubLN()
        {
            tiporegistroclubAD = new TiporegistroClubAD();
        }
        public void agregar(string descripcion, string ubicacion, string telefono, string inscripcion, int estado, int idTipoClub)
        {
            //validacion de datos
            decimal resultado = 0;
            string valorLimpio = inscripcion.Replace(',', '.');
            if (string.IsNullOrEmpty(descripcion) || !decimal.TryParse(valorLimpio, out resultado))
            {
                throw new Exception("Coloca los datos correctamente");
            }
            try
            {
                tiporegistroclubAD.agregar(new TiporegistroClub()
                {
                    descripcion = descripcion,
                    ubicacion = ubicacion,
                    telefono = telefono,
                    costoInscripcion = resultado,
                    estado = estado,
                    idtipoclub = idTipoClub
                });

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public void modificar(string descripcion, string ubicacion, string telefono, string inscripcion, int estado, int idTipoClub, int idRegistroclub)
        {
            
            decimal resultado = 0;
            string valorLimpio = inscripcion.Replace(',', '.');
            if (string.IsNullOrEmpty(descripcion) || !decimal.TryParse(valorLimpio, out resultado))
            {
                throw new Exception("Coloca los datos correctamente");
            }
            try
            {
                tiporegistroclubAD.modificar(new TiporegistroClub()
                {
                    descripcion = descripcion,
                    ubicacion =ubicacion,
                    telefono = telefono,
                    costoInscripcion = resultado,
                    estado = estado,
                    idtipoclub=idTipoClub,
                    idRegistroClub = idRegistroclub
                });

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public List<TiporegistroClub> listado()
        {
            try
            {
                return tiporegistroclubAD.listado();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public List<TiporegistroClub> listaFiltrada()
        {
            try
            {
                var lisfiltro = tiporegistroclubAD.listado()
                    .Where(x => x.estado == 0)
                    .ToList();
                return lisfiltro;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
