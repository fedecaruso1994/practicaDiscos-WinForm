using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Disco
    {   
        public int Id { get; set; }
        [DisplayName("Título")]
        public string Titulo { get; set; }

        [DisplayName("Lanzamiento")]
        public DateTime? FechaLanzamiento { get; set; }
        [DisplayName("Canciones")]
        public int? CantidadCanciones { get; set; }
        public string UrlImagenTapa { get; set; } //Acpta null 
        public Artista Artista { get; set; } // Acepta null 

        [DisplayName("Género")]
        public Genero Genero { get; set; } // Acepta null 

    }
}
