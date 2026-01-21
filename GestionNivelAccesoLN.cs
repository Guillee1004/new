using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class GestionNivelAccesoLN
    {

        private readonly GestionNivelAccesoAD GestionnivelAccesoAD; //READONLY solo se puede crear una vez

        public GestionNivelAccesoLN()
        {
            GestionnivelAccesoAD = new GestionNivelAccesoAD();
        }
        public void agregar(string costo, bool vigencia, int idClub, int idNivelAcceso)
        {
            //validacion de datos
            decimal resultado = 0;
            string valorLimpio = costo.Replace(',', '.');
            if (string.IsNullOrEmpty(costo) || !decimal.TryParse(valorLimpio, out resultado))
            {
                throw new Exception("Coloca los datos correctamente");
            }
            try
            {
                GestionnivelAccesoAD.agregar(new GestionNivelAccesoClub()
                {   
                    vigencia = vigencia,
                    Costo = resultado,
                    idClub = idClub,
                    idNivelAcceso = idNivelAcceso
                   
                });

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public void modificar(int idaccesoClub, string costo, bool vigencia, int idClub, int idNivelAcceso)
        {

            decimal resultado = 0;
            string valorLimpio = costo.Replace(',', '.');
            if (string.IsNullOrEmpty(costo) || !decimal.TryParse(valorLimpio, out resultado))
            {
                throw new Exception("Coloca los datos correctamente");
            }
            try
            {
                GestionnivelAccesoAD.modificar(new GestionNivelAccesoClub()
                {
                    IDaccesoclub = idaccesoClub,
                    vigencia = vigencia,
                    Costo = resultado,
                    idClub = idClub,
                    idNivelAcceso = idNivelAcceso

                });

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public List<GestionNivelAccesoClub> listado( int idClub)
        {
            try
            {
                return GestionnivelAccesoAD.listado(idClub);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public bool validacion(int idclub, int idnivelacceso)
        {
            bool validacion = false;
            GestionNivelAccesoClub? dato = listado(idclub)
                .FirstOrDefault(x => x.idNivelAcceso == idnivelacceso);

            if( dato != null)
            {
                throw new Exception("No es posible registrar el mismo nivel de acceso");
            }
            else
            {
                validacion = true;
            }
            return validacion;
        }

        public List<GestionNivelAccesoClub> listaFiltrada( int idclub)
        {
            try
            {
                var lisfiltro = GestionnivelAccesoAD.listado(idclub)
                    .Where(x => x.vigencia == true)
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
