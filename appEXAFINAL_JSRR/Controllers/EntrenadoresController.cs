using appEXAFINAL_JSRR.Models;
using appEXAFINAL_JSRR.Models.Dtos;
using appEXAFINAL_JSRR.Repositorio.IRepositorio;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace appEXAFINAL_JSRR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntrenadoresController : ControllerBase
    {
        private readonly IEntrenadorRepositorio _eRepo;
        private readonly IMapper _mapper;

        public EntrenadoresController(IEntrenadorRepositorio eRepo, IMapper mapper)
        {
            _eRepo = eRepo;
            _mapper = mapper;
        }

        // Endpoint GET para listar registros
        [HttpGet]
        public IActionResult GetEntrenadores()
        {
            var lista = _eRepo.LeerEntrenadores();
            var listaDto = _mapper.Map<List<EntrenadorDto>>(lista);
            return Ok(listaDto);
        }

        // Endpoint POST para registrar nuevos datos
        [HttpPost]
        public IActionResult CrearEntrenador([FromBody] CrearEntrenadorDto crearDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entrenador = _mapper.Map<Entrenador>(crearDto);
            if (!_eRepo.CrearEntrenador(entrenador))
            {
                return StatusCode(500, "Error al guardar el registro");
            }
            return Ok();
        }
    }
}
