using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Negocio
{
    public class AccesoDatos // En esta clase centralizamos la conexìon a BD
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        public SqlDataReader Lector { get { return lector; } } //Property solo para lectura del lector. 

        public AccesoDatos()
        {
            conexion = new SqlConnection("server=.\\SQLEXPRESS; database=DISCOS_DB; integrated security=true;");
            //en lugar de asignarselo a la property ConnectionString se lo paso por parametro, el metodo està sobrecargado. 
            // seria: conexion.ConnectionString = "Aqui toda la coneccion"
            comando = new SqlCommand();
        }

        public void SetearConsulta(string consulta)
        {
            comando.Parameters.Clear();
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta;
        }
        //Metodo para setear la consulta, le pasamos la consulta SQL por parametro. Previo definimos el tipo de consulta. 
        // Podriamos tener otro metodo para setear la consulta por StoreProcedure.
        public void EjecutarLectura()
        {
            comando.Connection = conexion;
            try
            {
                comando.Connection.Open();
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw ex;
            }//ejecutamos la lectura a DB, abrimos conexion y guardamos la ejecucion en el lector. 
        }


        public void EjecutarAccion()
        {

            comando.Connection = conexion;
            try
            {
               conexion.Open();
               comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SetearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(nombre, valor );
        }
        public void CerrarConexion()
        {
            if (lector != null) 
                lector.Close();
            conexion.Close();
        }
    }
}
