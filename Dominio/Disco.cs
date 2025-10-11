using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Disco
    {
        public string Titulo { get; set; } 
        public DateTime? FechaLanzamiento { get; set; }
        public int? CantidadCanciones { get; set; }
        public string UrlImagenTapa { get; set; } //Acpta null 
        public Artista Artista { get; set; } // Acepta null 
        public Genero Genero { get; set; } // Acepta null 

    }
}
