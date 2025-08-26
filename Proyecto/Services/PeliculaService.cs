using Proyecto.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto.Services
{
    public class PeliculaService
    {
        public Pelicula ObtenerPelicula()
        {
            return new Pelicula()
            {
                Titulo = "Leonidas de los 300",
                Duracion = 115,
                Pais = "USA",
                Publicacion = new DateTime(2013, 12, 5)
            };
        }

        public List<Pelicula> ObtenerPeliculas()
        {
            var pelicula1 = new Pelicula()
            {

                Titulo = "Leonidas de los 300",
                Duracion = 115,
                Pais = "USA",
                Publicacion = new DateTime(2013, 12, 5)
            };
            var pelicula2 = new Pelicula()
            {

                Titulo = "Captain America: Civil War",
                Duracion = 147,
                Pais = "USA",
                Publicacion = new DateTime(2016, 6, 12)
            };
            return new List<Pelicula> { pelicula1, pelicula2 };
        }

    }
}