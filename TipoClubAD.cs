using CapaModelos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class TipoClubAD
    {
        public void agregar(TipoClub nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("INSERT INTO TipoClub(descripcion, vigencia) "+
                        "VALUES(@descripcion, @vigencia)", cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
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
        public void modificar(TipoClub nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("update tipoClub " + 
                        "set descripcion = @descripcion, vigencia = @vigencia "+
                        "where idTipoClub = @idTipoClub",cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
                    cmd.Parameters.AddWithValue("@vigencia", nuevo.vigencia);
                    cmd.Parameters.AddWithValue("@idTipoclub", nuevo.idTipoClub);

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
        public List<TipoClub> listado()
        {
            var lista = new List<TipoClub>();

            try
            {
                using(var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("select * from Tipoclub", cn);

                    //ejecutar y recuperar los regisstros de la tabla
                    SqlDataReader dr= cmd.ExecuteReader();
                    //convertir las tuplas a objetos
                    while (dr.Read())
                    {
                        lista.Add(new TipoClub()
                        {
                            idTipoClub=dr.GetInt32(0),
                            descripcion = dr.GetString(1),
                            vigencia = dr.GetBoolean(2)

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
