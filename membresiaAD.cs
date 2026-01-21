using CapaModelos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class membresiaAD
    {
        public void agregar(Membresia nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("pa_registro_membresia", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@costo", nuevo.costoMensual);
                    cmd.Parameters.AddWithValue("@fechaInicio", nuevo.fechaInicio);
                    cmd.Parameters.AddWithValue("@fechaFinal", nuevo.fechaFinal);
                    cmd.Parameters.AddWithValue("@estado", nuevo.estado);
                    cmd.Parameters.AddWithValue("@idSocio", nuevo.idSocio);
                    cmd.Parameters.AddWithValue("@idNivelAccesoClub", nuevo.idgestionAccesoClub);

                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public decimal monto(int idclub, int nivelaccesoclub, int tiposocio)
        {
            decimal costomensual = 0;
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("pa_calcularCostoMensualMembresia", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idclub", idclub);
                    cmd.Parameters.AddWithValue("@idnivelaccesoclub", nivelaccesoclub);
                    cmd.Parameters.AddWithValue("@idtiposocio", tiposocio);

                    SqlParameter costoParan = new SqlParameter("@costoMensual", System.Data.SqlDbType.Decimal)
                    {
                        Precision = 8,
                        Scale = 2,
                        Direction = System.Data.ParameterDirection.Output,
                                
                    };
                    cmd.Parameters.Add(costoParan);
                    cmd.ExecuteNonQuery();

                    if (costoParan.Value != DBNull.Value)
                    {
                        costomensual = Convert.ToInt32(costoParan.Value);

                    }

                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return costomensual;

        }
        public List<Membresia> listar(int idSocio)
        {
            var lista = new List<Membresia>();
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    string sql = @"
                SELECT m.idMembresia, m.costoMensual, m.fechaInicio, m.fechaFinal, m.estado, 
                       m.idSocio, m.idNivelAccesoClub,
                       n.descripcion AS NomNivel
                FROM Membresia m
                INNER JOIN NivelAccesoClub ac ON m.idNivelAccesoClub = ac.idNivelAccesoClub
                INNER JOIN NivelAcceso n ON ac.idNivelAcceso = n.idNivelAcceso
                WHERE m.idSocio = @idSocio";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@idSocio", idSocio);

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new Membresia()
                        {
                            idMembresia = Convert.ToInt32(dr["idMembresia"]),
                            costoMensual = Convert.ToDecimal(dr["costoMensual"]),
                            fechaInicio = DateOnly.FromDateTime(Convert.ToDateTime(dr["fechaInicio"])),
                            fechaFinal = DateOnly.FromDateTime(Convert.ToDateTime(dr["fechaFinal"])),
                            estado = Convert.ToInt32(dr["estado"]),
                            idSocio = Convert.ToInt32(dr["idSocio"]),
                            idgestionAccesoClub = Convert.ToInt32(dr["idNivelAccesoClub"]),
                            NombreNivel = dr["NomNivel"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
            return lista;
        }
        public void modificar(Membresia obj)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    string sql = @"UPDATE Membresia 
                                   SET costoMensual=@costo, fechaInicio=@ini, fechaFinal=@fin, 
                                       estado=@est, idAccesoClub=@idAcceso 
                                   WHERE idMembresia=@id";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@costo", obj.costoMensual);
                    cmd.Parameters.AddWithValue("@ini", obj.fechaInicio);
                    cmd.Parameters.AddWithValue("@fin", obj.fechaFinal);
                    cmd.Parameters.AddWithValue("@est", obj.estado);
                    cmd.Parameters.AddWithValue("@idAcceso", obj.idgestionAccesoClub);
                    cmd.Parameters.AddWithValue("@id", obj.idMembresia);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            { 
                throw new Exception(ex.Message); 
            }
        }

    }
}
