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
    public class GestionNivelAccesoAD
    {
        public void agregar(GestionNivelAccesoClub nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO AccesoClub(costo, vigencia , idClub , idNivelAcceso) " +
                        "VALUES(@costo,@vigencia, @idClub, @idNivelAcceso)", cn);
                    cmd.Parameters.AddWithValue("@costo", nuevo.Costo);
                    cmd.Parameters.AddWithValue("@vigencia", nuevo.vigencia);
                    cmd.Parameters.AddWithValue("@idClub", nuevo.idClub);
                    cmd.Parameters.AddWithValue("@idNivelAcceso", nuevo.idNivelAcceso);

                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public void modificar(GestionNivelAccesoClub nuevo)
        {
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("update AccesoClub " +
                        "set costo = @costo, vigencia = @vigencia, idClub = @idclub, idNivelAcceso = @idnivelAcceso " +
                        "where idAccesoClub = @idAccesoclub", cn);
                    cmd.Parameters.AddWithValue("@costo", nuevo.Costo);
                    cmd.Parameters.AddWithValue("@vigencia", nuevo.vigencia);
                    cmd.Parameters.AddWithValue("@idClub", nuevo.idClub);
                    cmd.Parameters.AddWithValue("@idNivelAcceso", nuevo.idNivelAcceso);
                    cmd.Parameters.AddWithValue("@idAccesoClub", nuevo.IDaccesoclub);
                   
                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public List<GestionNivelAccesoClub> listado(int idclub)
        {
            var lista = new List<GestionNivelAccesoClub>();
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT
                    A.idNivelAccesoClub AS idAccesoClub,
                    A.costoAcceso AS costo,
                    A.vigente AS vigencia,
                    A.idClub,
                    A.idNivelAcceso,
                    N.descripcion AS NivelAcceso
                FROM NivelAccesoClub A
                INNER JOIN NivelAcceso N
                    ON A.idNivelAcceso = N.idNivelAcceso
                WHERE A.idClub = @idClub", cn);

                    cmd.Parameters.Add("@idClub", SqlDbType.Int).Value = idclub;
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new GestionNivelAccesoClub()
                        {
                            IDaccesoclub = Convert.ToInt32(dr["idAccesoClub"]),
                            Costo = Convert.ToDecimal(dr["costo"]),
                            vigencia = Convert.ToBoolean(dr["vigencia"]),
                            idClub = Convert.ToInt32(dr["idClub"]),
                            idNivelAcceso = Convert.ToInt32(dr["idNivelAcceso"]),
                            descripcionAcceso = dr["NivelAcceso"].ToString()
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
        public decimal calcularCostoMensual (int idClub, int idNivelAcceso, int idtiposocio)
        {
            decimal costoMensual = 0;
            try
            {
                using (var cn = Conexion.getConexion())
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("pa_calcularCostoMensualMembresia", cn);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idclub", idClub);
                    cmd.Parameters.AddWithValue("@idnivelacceso", idNivelAcceso);
                    cmd.Parameters.AddWithValue("@idsocio", idtiposocio);

                    SqlParameter costoParam = new SqlParameter("@costoMensual", System.Data.SqlDbType.Decimal)
                    {
                        Precision = 8,
                        Scale = 2,
                        Direction = System.Data.ParameterDirection.Output,
                    };
                    cmd.Parameters.Add(costoParam);
                    cmd.ExecuteNonQuery();

                    if(costoParam.Value != DBNull.Value)
                    {
                        costoMensual = Convert.ToDecimal(costoParam.Value);
                    }

                    
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return costoMensual;

        }
    }
}

