using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using ProcesoCRUD.Entidades;

namespace ProcesoCRUD.Datos
{
    public class D_Contactos
    {
        public DataTable Listado_ca()
            {
            NpgsqlDataReader res;
            DataTable Tabla = new DataTable();

            NpgsqlConnection con = new NpgsqlConnection();
            try
            {
                con = Conexion.getInstancia().CrearConexion();
                NpgsqlCommand Comando = 
                    new NpgsqlCommand("SELECT descripcion_ca, codigo_ca FROM tb_cargos WHERE activo = true", con);
                Comando.CommandType = CommandType.Text;
                con.Open();
                res = Comando.ExecuteReader();
                Tabla.Load(res);
                return Tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

		public DataTable Listado_co(string cTexto)
		{
			NpgsqlDataReader res;
			DataTable Tabla = new DataTable();

			NpgsqlConnection con = new NpgsqlConnection();
			try
			{
				con = Conexion.getInstancia().CrearConexion();
				NpgsqlCommand Comando =
					new NpgsqlCommand("SELECT (func_listado_co('"+cTexto+"')).*", con);
				Comando.CommandType = CommandType.Text;
				con.Open();
				res = Comando.ExecuteReader();
				Tabla.Load(res);
				return Tabla;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				if (con.State == ConnectionState.Open) con.Close();
			}
		}

        public string Guardar_co(int nOpcion, E_Contactos pl)
        {
            string Rpta = "";
            string SQL = "";

			string SentenciaSQL01 = "INSERT INTO tb_contactos (nombre_co, nromovil_co,correo_co, fechanac_co, codigo_ca) "+
                                   "VALUES ('"+pl.nombre_co+"', '"+pl.nromovil_co+"', '"+
                                   pl.correo_co+"', '"+pl.fechanac_co+"', '"+pl.codigo_ca+"')";

            string SentenciaSQL02 = "UPDATE tb_contactos SET nombre_co = '"+pl.nombre_co +
                                   "', nromovil_co = '"+pl.nromovil_co+
                                   "', correo_co = '"+pl.correo_co+
                                   "', fechanac_co = '"+pl.fechanac_co+
                                   "', codigo_ca = '"+pl.codigo_ca+
                                   "' WHERE codigo_co = '"+pl.codigo_co+"'";

            SQL = nOpcion == 1 ? SentenciaSQL01 : SentenciaSQL02;
			NpgsqlConnection con = new NpgsqlConnection();
            try
            {
                con = Conexion.getInstancia().CrearConexion();
                NpgsqlCommand Comando = new NpgsqlCommand(SQL, con);
                Comando.CommandType = CommandType.Text;
				con.Open();
                Rpta = Comando.ExecuteNonQuery() >= 1 ? "OK": "No se pudo completar la tarea";
			}
            catch (Exception ex)
            {
                Rpta = ex.Message;
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
            return Rpta;
		}


		public string Eliminar_co(int nCodigo_co)
		{
            string Rpta = "";
            string SQL = "UPDATE tb_contactos SET activo = false WHERE codigo_co = '"+nCodigo_co+"'";

			NpgsqlConnection con = new NpgsqlConnection();
			try
			{
				con = Conexion.getInstancia().CrearConexion();
				NpgsqlCommand Comando = new NpgsqlCommand(SQL, con);
				Comando.CommandType = CommandType.Text;
				con.Open();
				Rpta = Comando.ExecuteNonQuery() >= 1 ? "OK" : "No se pudo eliminar la información";
			}
			catch (Exception ex)
			{
				Rpta = ex.Message;
			}
			finally
			{
				if (con.State == ConnectionState.Open) con.Close();
			}
			return Rpta;
		}
	}
}
