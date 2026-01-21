using CapaModelos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class SocioAD
    {
        public List<Socio> listado()
        {
            var lista = new List<Socio>();
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    // JOIN para traer el nombre del tipo de socio
                    string sql = "SELECT s.*, t.descripcion as NomTipo " +
                                 "FROM Socio s " +
                                 "INNER JOIN TipoSocio t ON s.idTipoSocio = t.idTipoSocio";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new Socio()
                        {
                            idSocio = Convert.ToInt32(dr["idSocio"]),
                            dni = dr["dni"].ToString(),
                            nombres = dr["nombres"].ToString(),
                            apPat = dr["apPat"].ToString(),
                            apMat = dr["apMat"].ToString(),
                            genero = dr["genero"].ToString(),
                            fechaNac = DateOnly.FromDateTime(Convert.ToDateTime(dr["fechaNac"])),
                            estado = Convert.ToBoolean(dr["estado"]),
                            idTipoSocio = Convert.ToInt32(dr["idTipoSocio"]),
                            NombreTipo = dr["NomTipo"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
            return lista;
        }

        public void agregar(Socio obj)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    string sql = "INSERT INTO Socio(DNI, nombres, apPat, apMat, genero, fechaNac, estado, idTipoSocio) " +
                                 "VALUES(@dni, @nombres, @apPat, @apMat, @genero, @fechaNac, @estado, @idTipo)";
                    SqlCommand cmd = new SqlCommand(sql, cn);

                    cmd.Parameters.AddWithValue("@dni", obj.dni);
                    cmd.Parameters.AddWithValue("@nombres", obj.nombres);
                    cmd.Parameters.AddWithValue("@apPat", obj.apPat);
                    cmd.Parameters.AddWithValue("@apMat", obj.apMat);
                    cmd.Parameters.AddWithValue("@genero", obj.genero);
                    cmd.Parameters.AddWithValue("@fechaNac", obj.fechaNac);
                    cmd.Parameters.AddWithValue("@estado", obj.estado);
                    cmd.Parameters.AddWithValue("@idTipo", obj.idTipoSocio);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        public void modificar(Socio obj)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    string sql = "UPDATE Socio SET DNI=@dni, nombres=@nombres, apPat=@apPat, apMat=@apMat, " +
                                 "genero=@genero, fechaNac=@fechaNac, estado=@estado, idTipoSocio=@idTipo " +
                                 "WHERE idSocio=@idSocio";
                    SqlCommand cmd = new SqlCommand(sql, cn);

                    cmd.Parameters.AddWithValue("@dni", obj.dni);
                    cmd.Parameters.AddWithValue("@nombres", obj.nombres);
                    cmd.Parameters.AddWithValue("@apPat", obj.apPat);
                    cmd.Parameters.AddWithValue("@apMat", obj.apMat);
                    cmd.Parameters.AddWithValue("@genero", obj.genero);
                    cmd.Parameters.AddWithValue("@fechaNac", obj.fechaNac);
                    cmd.Parameters.AddWithValue("@estado", obj.estado);
                    cmd.Parameters.AddWithValue("@idTipo", obj.idTipoSocio);
                    cmd.Parameters.AddWithValue("@idSocio", obj.idSocio);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }
    }
}
