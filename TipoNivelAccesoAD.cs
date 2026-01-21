using CapaModelos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class TipoNivelAccesoAD
    {
        public void agregar(TipoNivelAcceso nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("INSERT INTO NivelAcceso(descripcion) " +
                        "VALUES(@descripcion)", cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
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
        public void modificar(TipoNivelAcceso nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("update NivelAcceso " +
                        "set descripcion = @descripcion " +
                        "where idNivelAcceso = @idNivelAcceso", cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
                    cmd.Parameters.AddWithValue("@idNivelAcceso", nuevo.idNivelAcceso);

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
        public List<TipoNivelAcceso> listado()
        {
            var lista = new List<TipoNivelAcceso>();

            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("select * from NivelAcceso", cn);

                    //ejecutar y recuperar los regisstros de la tabla
                    SqlDataReader dr = cmd.ExecuteReader();
                    //convertir las tuplas a objetos
                    while (dr.Read())
                    {
                        lista.Add(new TipoNivelAcceso()
                        {
                            idNivelAcceso = dr.GetInt32(0),
                            descripcion = dr.GetString(1),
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

