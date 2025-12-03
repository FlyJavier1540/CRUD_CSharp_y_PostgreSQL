using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace ProcesoCRUD.Datos
{
    public class Conexion
    {
        private string BasedeDatos;
        private string Servidor;
        private string Puerto;
        private string Usuario;
        private string Password;
        private static Conexion con = null;

        private Conexion()
        {
            this.BasedeDatos = "db_aprendizaje";
            this.Servidor = "localhost";
            this.Puerto = "5432";
            this.Usuario = "soporte";
            this.Password = "soporte";
        }

        public NpgsqlConnection CrearConexion()
        {
            NpgsqlConnection cn = new NpgsqlConnection();
            try
            {
                cn.ConnectionString = "Server=" + this.Servidor + ";Port=" + this.Puerto + ";User Id=" + this.Usuario + ";Password=" + this.Password + ";Database=" + this.BasedeDatos + ";";
            }
            catch (Exception ex)
            {
                cn = null;
                throw ex;
            }
            return cn;
        }

        public static Conexion getInstancia()
        {
            if (con == null)
            {
                con = new Conexion();
            }
            return con;
        }
    }
}
