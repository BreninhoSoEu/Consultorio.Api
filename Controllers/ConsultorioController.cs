using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Consultorio.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultorioController : ControllerBase
    {
        private readonly Data.AppDbContext _context;
        private readonly Services.ViaCepService _viaCepService;

        public ConsultorioController(Data.AppDbContext context, Services.ViaCepService viaCepService)
        {
            _context = context;
            _viaCepService = viaCepService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Models.Consultorio>>> GetConsultorios()
        {
            var consultorios = await Task.Run(() => _context.Consultorios.ToList());
            return Ok(consultorios);
        }


        [HttpPost]
        public async Task<IActionResult> PostConsultorio(Models.Consultorio consultorio)
        {
            var endereco = await _viaCepService.BuscarEnderecoAsync(consultorio.Cep);

            if (endereco != null)
            {
                consultorio.Logradouro = endereco.logradouro;
                consultorio.Bairro = endereco.bairro;
                consultorio.Localidade = endereco.localidade;
                consultorio.Uf = endereco.uf;
            }
            else
            {
                return BadRequest("CEP inválido ou não encontrado.");
            }
            _context.Consultorios.Add(consultorio);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetConsultorios), new { id = consultorio.Id }, consultorio);
        }




    }
}