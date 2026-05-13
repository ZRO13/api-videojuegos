using ApiVideojuegos.Models;

namespace ApiVideojuegos.Repositories
{
    public class VideojuegoRepository : IVideojuegoRepository
    {
        private static List<Videojuego> videojuegos = new List<Videojuego>
        {
             new Videojuego
            {
                Id = 1,
                Nombre = "Data Scientist Simulator",
                Genero = "Simulación",
                Disponible = true
            },
            new Videojuego
            {
                Id = 2,
                Nombre = "Big Data Racing",
                Genero = "Carreras",
                Disponible = true
            },
            new Videojuego
            {
                Id = 3,
                Nombre = "SQL Warriors",
                Genero = "Estrategia",
                Disponible = false
            },
            new Videojuego
            {
                Id = 4,
                Nombre = "Machine Learning Quest",
                Genero = "Aventura",
                Disponible = true
            }
        };

        public List<Videojuego> ObtenerTodos()
        {
            return videojuegos;
        }

        public Videojuego? ObtenerPorId(int id)
        {
            return videojuegos.FirstOrDefault(v => v.Id == id);
        }

        public void Agregar(Videojuego videojuego)
        {
            int nuevoId = videojuegos.Count > 0 ? videojuegos.Max(v => v.Id) + 1 : 1;
            videojuego.Id = nuevoId;
            videojuegos.Add(videojuego);
        }

        public bool Actualizar(int id, Videojuego videojuegoActualizado)
        {
            var videojuego = videojuegos.FirstOrDefault(v => v.Id == id);

            if (videojuego == null)
            {
                return false;
            }

            videojuego.Nombre = videojuegoActualizado.Nombre;
            videojuego.Genero = videojuegoActualizado.Genero;
            videojuego.Disponible = videojuegoActualizado.Disponible;

            return true;
        }

        public bool Eliminar(int id)
        {
            var videojuego = videojuegos.FirstOrDefault(v => v.Id == id);

            if (videojuego == null)
            {
                return false;
            }

            videojuegos.Remove(videojuego);

            return true;
        }
    }
}