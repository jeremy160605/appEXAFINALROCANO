using appEXAFINAL_JSRR.Models;
using appEXAFINAL_JSRR.Models.Dtos;
using AutoMapper;

namespace appEXAFINAL_JSRR.EntrenadorMapper
{
    public class EntrenadorMapper : Profile
    {
        public EntrenadorMapper()
        {
            CreateMap<Entrenador, EntrenadorDto>().ReverseMap();
            CreateMap<CrearEntrenadorDto, Entrenador>();
        }
    }
}
