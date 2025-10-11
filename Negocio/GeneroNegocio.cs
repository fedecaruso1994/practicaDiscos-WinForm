using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dominio;

namespace Negocio
{
   public class GeneroNegocio
    {
        public List<Genero> listar()
        {
            List<Genero> listaGeneros = new List<Genero>();
            AccesoDatos accesoDatos = new AccesoDatos();

            try
            {
                accesoDatos.SetearConsulta("Select Id, Descripcion from GENEROS");
                accesoDatos.EjecutarLectura();

                while (accesoDatos.Lector.Read()){

                    Genero aux = new Genero();

                    aux.Id = (int)accesoDatos.Lector["Id"];
                    aux.Descripcion = (string)accesoDatos.Lector["Descripcion"];

                    listaGeneros.Add(aux);
                    

                }


                return listaGeneros;
            }
            catch (Exception)
            {

                throw;
            }
            finally {

                accesoDatos.CerrarConexion();
            }
        }
    }
}
