using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class TipoNivelAccesoLN
    {
        private readonly TipoNivelAccesoAD tipoNivelAccesoAD; //READONLY solo se puede crear una vez

        public TipoNivelAccesoLN()
        {
            tipoNivelAccesoAD = new TipoNivelAccesoAD();
        }
        public void agregar(string descripcion)
        {
            //Validaciones de datos
            if (string.IsNullOrEmpty(descripcion))
            {
                throw new Exception("La descripción no puedo estar Vacía");
            }

            try
            {
                tipoNivelAccesoAD.agregar(new TipoNivelAcceso()
                {
                    descripcion = descripcion,
                    
                });
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        public void modificar(string descripcion,int tipoNivelAcceso)
        {
            //Validaciones de datos
            if (string.IsNullOrEmpty(descripcion))
            {
                throw new Exception("La descripción no puedo estar Vacía");
            }

            try
            {
                tipoNivelAccesoAD.modificar(new TipoNivelAcceso()
                {
                    descripcion = descripcion,
                    idNivelAcceso = tipoNivelAcceso

                });
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        public List<TipoNivelAcceso> listado()
        {
            try
            {
                return tipoNivelAccesoAD.listado();
            }
            catch (Exception ex)

            {

                throw new Exception(ex.Message);
            }

        }



    }
}
