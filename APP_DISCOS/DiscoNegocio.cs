using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; //TENGO QUE INCLUIR ESTA LIBRERIA PARA TRABAJAR CON SQL

namespace APP_DISCOS
{
    internal class DiscoNegocio //CLASE DE ACCESO A DATOS
    {
        public List<Disco> Listar()
        {
            List<Disco> listaDiscos = new List<Disco>();
            SqlConnection conexion = new SqlConnection(); // para conexion
            SqlCommand comando = new SqlCommand(); // para realizar acciones
            SqlDataReader lector; 

            try
            {
                conexion.ConnectionString = "server=.\\SQLEXPRESS; database=DISCOS_DB; integrated security=true;"; //Configuro la conexion a BBDD
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = "SELECT Titulo, FechaLanzamiento, CantidadCanciones FROM DISCOS"; //Aqui es donde le paso la consulta SQL
                comando.Connection = conexion; // El comando que yo le cargué antes (la query) lo voy a ejecutar en la coxxion que le cargue antes

                conexion.Open();
                lector = comando.ExecuteReader();
                //Hasta aca tengo todos los datos en mi variable lector

                while (lector.Read()) // le .read va leyendo linea por linea y devuelve true si hay datos, ya nos posiciona en cadalinea para realizar acciones y luego pasa a la siguiente. 

                {
                  Disco aux = new Disco();
                    aux.Titulo = (string)lector["Titulo"];
                    aux.FechaLanzamiento = (DateTime)lector["FechaLanzamiento"];
                    aux.CantidadCanciones = (int)lector["CantidadCanciones"];
                    
                    listaDiscos.Add(aux);
         
                }
                conexion.Close(); //Por ahora lo colocamos aqui, luego será modificado.
                return listaDiscos;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
