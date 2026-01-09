using appEXAFINAL_JSRR.Datos;
using appEXAFINAL_JSRR.Models;
using appEXAFINAL_JSRR.Repositorio.IRepositorio;

namespace appEXAFINAL_JSRR.Repositorio
{
    public class EntrenadorRepositorio : IEntrenadorRepositorio
    {
        private readonly AplicacionDbContext _bd;
        public EntrenadorRepositorio(AplicacionDbContext bd) => _bd = bd;

        public ICollection<Entrenador> LeerEntrenadores() => _bd.Entrenadores.ToList();

        public bool CrearEntrenador(Entrenador entrenador)
        {
            _bd.Entrenadores.Add(entrenador);
            return Guardar();
        }

        public bool Guardar() => _bd.SaveChanges() >= 0;
    }
}
