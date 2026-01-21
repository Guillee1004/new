using CapaModelos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class TiporegistroClubAD
    {
        public void agregar(TiporegistroClub nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("INSERT INTO club(descripcion, ubicacion , telefono , costoInscripcion, estado, idTipoClub) " +
                        "VALUES(@descripcion,@ubicacion, @telefono, @costoInscripcion, @estado, @idTipoClub)", cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
                    cmd.Parameters.AddWithValue("@ubicacion", nuevo.ubicacion);
                    cmd.Parameters.AddWithValue("@telefono", nuevo.telefono);
                    cmd.Parameters.AddWithValue("@costoInscripcion", nuevo.costoInscripcion);
                    cmd.Parameters.AddWithValue("@estado", nuevo.estado);
                    cmd.Parameters.AddWithValue("@idTipoClub", nuevo.idtipoclub);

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
        public void modificar(TiporegistroClub nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // Crear un objeto para enviar la sentencia INSERT INTO
                    SqlCommand cmd = new SqlCommand("update Club " +
                        "set descripcion = @descripcion, ubicacion = @ubicacion, telefono = @telefono, costoInscripcion = @costoInscripcion, estado = @estado, idTipoClub = @idtipoclub " +
                        "where idClub = @idregistroclub", cn);
                    // Enviar parametros del INSERT INTO
                    cmd.Parameters.AddWithValue("@descripcion", nuevo.descripcion);
                    cmd.Parameters.AddWithValue("@ubicacion", nuevo.ubicacion);
                    cmd.Parameters.AddWithValue("@telefono", nuevo.telefono);
                    cmd.Parameters.AddWithValue("@costoInscripcion", nuevo.costoInscripcion);
                    cmd.Parameters.AddWithValue("@estado", nuevo.estado);
                    cmd.Parameters.AddWithValue("@idTipoClub", nuevo.idtipoclub);
                    cmd.Parameters.AddWithValue("@idRegistroClub", nuevo.idRegistroClub);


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
        public List<TiporegistroClub> listado()
        {
            var lista = new List<TiporegistroClub>();

            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("select * from club", cn);

                    //ejecutar y recuperar los regisstros de la tabla
                    SqlDataReader dr = cmd.ExecuteReader();
                    //convertir las tuplas a objetos
                    while (dr.Read())
                    {
                        lista.Add(new TiporegistroClub()
                        {
                            idRegistroClub = dr.GetInt32(0),
                            descripcion = dr.GetString(1),
                            ubicacion = dr.GetString(2),
                            telefono = dr.GetString(3),
                            costoInscripcion = dr.GetDecimal(4),
                            estado = dr.GetInt32(5),
                            idtipoclub = dr.GetInt32(6)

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
