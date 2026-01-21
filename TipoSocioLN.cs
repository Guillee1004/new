using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class TipoSocioLN
    {
        private readonly TipoSocioAD tiposocioAD;

        public TipoSocioLN()
        {
            tiposocioAD = new TipoSocioAD();
        }

        public void agregar(string descripcion, string descuento, bool vigencia)
        {
            decimal resultado = 0;
            string valorLimpio = descuento.Replace(',', '.');

            if (string.IsNullOrEmpty(descripcion) ||
                !decimal.TryParse(valorLimpio, NumberStyles.Any, CultureInfo.InvariantCulture, out resultado))
            {
                throw new Exception("Coloca los datos correctamente");
            }

            try
            {
                tiposocioAD.agregar(new TipoSocio()
                {
                    descripcion = descripcion,
                    descuento = resultado,
                    vigencia = vigencia
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void modificar(string descripcion, string descuento, bool vigencia, int tipoSocio)
        {
            decimal resultado = 0;
            string valorLimpio = descuento.Replace(',', '.');

            if (string.IsNullOrEmpty(descripcion) ||
                !decimal.TryParse(valorLimpio, NumberStyles.Any, CultureInfo.InvariantCulture, out resultado))
            {
                throw new Exception("Coloca los datos correctamente");
            }

            try
            {
                tiposocioAD.modificar(new TipoSocio()
                {
                    descripcion = descripcion,
                    descuento = resultado,
                    vigencia = vigencia,
                    idTipoSocio = tipoSocio
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<TipoSocio> listado()
        {
            try
            {
                return tiposocioAD.listado();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}