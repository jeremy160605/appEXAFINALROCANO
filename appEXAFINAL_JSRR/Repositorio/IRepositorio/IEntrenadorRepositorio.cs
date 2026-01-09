using appEXAFINAL_JSRR.Models;

namespace appEXAFINAL_JSRR.Repositorio.IRepositorio
{
    public interface IEntrenadorRepositorio
    {
        ICollection<Entrenador> LeerEntrenadores();
        bool CrearEntrenador(Entrenador entrenador);
        bool Guardar();
    }
}
