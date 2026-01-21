using CapaModelos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class TipoSocioAD
    {
        public void agregar(TipoSocio nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("INSERT INTO TipoSocio( descripcion, descuento, vigencia) " +
                        "VALUES(@descripcion,@descuento, @vigencia)", cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
                    cmd.Parameters.AddWithValue("@descuento", nuevo.descuento);
                    cmd.Parameters.AddWithValue("@vigencia", nuevo.vigencia);

                    //Ejecutar el comando
                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void modificar(TipoSocio nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    
                    SqlCommand cmd = new SqlCommand("update TipoSocio " +
                        "set descripcion = @descripcion, descuento = @descuento, vigencia = @vigencia " +
                        "where idTipoSocio = @idTipoSocio", cn);
                    
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
                    cmd.Parameters.AddWithValue("@descuento", nuevo.descuento);
                    cmd.Parameters.AddWithValue("@vigencia", nuevo.vigencia);
                    cmd.Parameters.AddWithValue("@idTipoSocio", nuevo.idTipoSocio);

                    //Ejecutar el comando
                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public List<TipoSocio> listado()
        {
            var lista = new List<TipoSocio>();

            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("select * from TipoSocio", cn);

                    //ejecutar y recuperar los regisstros de la tabla
                    SqlDataReader dr = cmd.ExecuteReader();
                    //convertir las tuplas a objetos
                    while (dr.Read())
                    {
                        lista.Add(new TipoSocio()
                        {
                            idTipoSocio = dr.GetInt32(0),
                            descripcion = dr.GetString(1),
                            descuento = dr.GetDecimal(2),
                            vigencia = dr.GetBoolean(3)

                        });
                    }
                    dr.Close();
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return lista;
        }
    }
}

