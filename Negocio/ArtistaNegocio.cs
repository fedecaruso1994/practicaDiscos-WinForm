using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;
using System.Data.SqlClient;

namespace Negocio
{
    public class ArtistaNegocio
    {
        public List<Artista> listar()
		{
			List<Artista> listaArtistas= new List<Artista>();
			AccesoDatos accesoDatos = new AccesoDatos(); 

			try
			{
				accesoDatos.SetearConsulta("Select Id, Nombre From ARTISTA");
				accesoDatos.EjecutarLectura();

				while (accesoDatos.Lector.Read())
				{
					Artista aux = new Artista();
					aux.Id = (int)accesoDatos.Lector["Id"];
					aux.Nombre = (string)accesoDatos.Lector["Nombre"];
					listaArtistas.Add(aux);
				}
				return listaArtistas;
			}
			catch (Exception ex )
			{
				throw ex ;
			}
			finally 
			{
				accesoDatos.CerrarConexion();		
			}
        }	
    }
}
