using CapaDatos;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogicaNegocios
{
    public class TipoClubLN
    {
        private readonly TipoClubAD tipoClubAD; //READONLY solo se puede crear una vez

        public TipoClubLN()
        {
            tipoClubAD = new TipoClubAD();
        }
        public void agregar(string descripcion, bool vigencia)
        {
            //Validaciones de datos
            if (string.IsNullOrEmpty(descripcion))
            {
                throw new Exception("La descripción no puedo estar Vacía");
            }

            try
            {
                tipoClubAD.agregar(new TipoClub()
                {
                    descripcion = descripcion,
                    vigencia = vigencia
                });
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        public void modificar(string descripcion, bool vigencia, int tipoclub)
        {
            //Validaciones de datos
            if (string.IsNullOrEmpty(descripcion))
            {
                throw new Exception("La descripción no puedo estar Vacía");
            }

            try
            {
                tipoClubAD.modificar(new TipoClub()
                {
                    descripcion = descripcion,
                    vigencia = vigencia,
                    idTipoClub = tipoclub
                });
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        public List<TipoClub> listado()
        {
            try
            {
                return tipoClubAD.listado();
            }
            catch (Exception ex)

            {

                throw new Exception(ex.Message);
            }

        }


    }
}

