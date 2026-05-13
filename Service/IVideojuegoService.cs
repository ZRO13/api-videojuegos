using ApiVideojuegos.Models;

namespace ApiVideojuegos.Service
{
    public interface IVideojuegoService
    {
        List<Videojuego> ObtenerTodos();

        Videojuego? ObtenerPorId(int id);

        void Agregar(Videojuego videojuego);

        bool Actualizar(int id, Videojuego videojuegoActualizado);

        bool Eliminar(int id);
    }
}
