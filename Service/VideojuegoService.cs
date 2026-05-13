using ApiVideojuegos.Models;
using ApiVideojuegos.Repositories;
using ApiVideojuegos.Service;

namespace ApiVideojuegos.Service
{
    public class VideojuegoService : IVideojuegoService
    {
        private readonly IVideojuegoRepository _repository;

        public VideojuegoService(IVideojuegoRepository repository)
        {
            _repository = repository;
        }

        public List<Videojuego> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public Videojuego? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void Agregar(Videojuego videojuego)
        {
            _repository.Agregar(videojuego);
        }

        public bool Actualizar(int id, Videojuego videojuegoActualizado)
        {
            return _repository.Actualizar(id, videojuegoActualizado);
        }

        public bool Eliminar(int id)
        {
            return _repository.Eliminar(id);
        }
    }
}