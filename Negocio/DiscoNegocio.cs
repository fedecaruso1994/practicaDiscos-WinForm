using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; //TENGO QUE INCLUIR ESTA LIBRERIA PARA TRABAJAR CON SQL
using Dominio; // Hago accesible las clases de otro proyecto. 

namespace Negocio
{
    public class DiscoNegocio //CLASE DE ACCESO A DATOS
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
                comando.CommandText = @"Select D.Titulo, A.Nombre as Artista, G.Descripcion as Genero, D.FechaLanzamiento, D.CantidadCanciones, D.UrlImagenTapa,
                                        D.IdArtista, D.IdGenero , D.Id 
                                        From DISCOS D, ARTISTA A, GENEROS G 
                                        Where D.IdArtista = A.Id And D.IdGenero = G.Id And D.Activo = 1"; //Aqui es donde le paso la consulta SQL
                comando.Connection = conexion; // El comando que yo le cargué antes (la query) lo voy a ejecutar en la coxxion que le cargue antes

                conexion.Open();
                lector = comando.ExecuteReader();
                //Hasta aca tengo todos los datos en mi variable lector

                while (lector.Read()) // le .read va leyendo linea por linea y devuelve true si hay datos, ya nos posiciona en cadalinea para realizar acciones y luego pasa a la siguiente. 

                {
                    Disco aux = new Disco();
                    aux.Id = (int)lector["Id"];
                    aux.Titulo = (string)lector["Titulo"];
                    aux.FechaLanzamiento = (DateTime)lector["FechaLanzamiento"];
                    aux.CantidadCanciones = (int)lector["CantidadCanciones"];

                    //if(!(lector.IsDBNull(lector.GetOrdinal("UrlImagenTapa"))))
                    //    aux.UrlImagenTapa = (string)lector["UrlImagenTapa"];

                    if (!(lector["UrlImagenTapa"] is DBNull))
                        aux.UrlImagenTapa = (string)lector["UrlImagenTapa"];

                    aux.Artista = new Artista();
                    aux.Artista.Id = (int)lector["IdArtista"];
                    aux.Artista.Nombre = (string)lector["Artista"];
                    aux.Genero = new Genero();
                    aux.Genero.Id = (int)lector["IdGenero"];
                    aux.Genero.Descripcion = (string)lector["Genero"];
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

        public void Agregar(Disco nuevo)

        {
            AccesoDatos accesoDatos = new AccesoDatos();

            try
            {
                accesoDatos.SetearConsulta("Insert into DISCOS (Titulo, FechaLanzamiento, CantidadCanciones, IdGenero , IdArtista, UrlImagenTapa) values ( '" + nuevo.Titulo + "' , @FechaLanzamiento, " + nuevo.CantidadCanciones + ", @IdGenero, @IdArtista, @UrlImagenTapa)");
                accesoDatos.SetearParametro("@FechaLanzamiento", nuevo.FechaLanzamiento);
                accesoDatos.SetearParametro("@IdGenero", nuevo.Genero.Id);
                accesoDatos.SetearParametro("@IdArtista", nuevo.Artista.Id);
                accesoDatos.SetearParametro("@UrlImagenTapa", nuevo.UrlImagenTapa);
                accesoDatos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                accesoDatos.CerrarConexion();
            }
        }
        public void Modificar(Disco modificar)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearConsulta(@"update DISCOS set Titulo = @Titulo, FechaLanzamiento = @Fecha, CantidadCanciones = @Canciones, 
                                       UrlImagenTapa = @Url, IdGenero = @IdGenero, IdArtista = @IdGenero where Id = @Id;");
                datos.SetearParametro("@Titulo", modificar.Titulo);
                datos.SetearParametro("@Fecha", modificar.FechaLanzamiento);
                datos.SetearParametro("@Canciones", modificar.CantidadCanciones);
                datos.SetearParametro("@Url", modificar.UrlImagenTapa);
                datos.SetearParametro("@IdGenero", modificar.Genero.Id);
                datos.SetearParametro("@IdArtista", modificar.Artista.Id);
                datos.SetearParametro("@Id", modificar.Id);
                datos.EjecutarAccion();

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }
        public void Eliminar(int id)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearConsulta("delete from discos where id = @id");
                accesoDatos.SetearParametro("@id", id);
                accesoDatos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                accesoDatos.CerrarConexion();
            }
        }

        public void EliminarLogico(int id)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearConsulta("Update DISCOS set Activo = 0 Where id = @Id");
                accesoDatos.SetearParametro("@Id", id);
                accesoDatos.EjecutarAccion();



            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally{
                accesoDatos.CerrarConexion();
            }
        }

    }
}
