using CA_Notes.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CA_Notes.ApiV3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CourController : ControllerBase
    {
        private readonly string _defaultConnection;
        private readonly IConfiguration _configuration;

        public CourController(IConfiguration configuration)
        {
            _defaultConnection = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }

        // GET: CourController/getAll
        [HttpGet]
        [Route("[controller]/getAll")]
        public List<CourDto> Index()
        {
            CourDto courDto = new CourDto();
            var result = courDto.GetAllCours(_configuration);

            return result.ToList();
        }

        // GET: CourController/getOne?idcour=5
        [HttpGet]
        [Route("[controller]/getOne")]
        public CourDto Details(int idcour)
        {
            CourDto courDto = new CourDto();
            var result = courDto.GetOneCour(_configuration, idcour);
            return result;
        }

        // GET: CourController/Create
        [HttpPost]
        [Route("[controller]/createOne")]
        public CourDto Create(string nom, int idprofesseur)
        {
            CourDto courDto = new CourDto();
            var result = courDto.AddCour(_configuration, nom, idprofesseur);
            return result;
        }
        [HttpPut]
        [Route("[controller]/editOne")]
        public CourDto Edit(int idcours, string nom, int idprofesseur)
        {
            CourDto classeDto = new CourDto();
            var result = classeDto.EditCour(_configuration, idcours, nom, idprofesseur);
            return result;
        }
        [HttpDelete]
        [Route("[controller]/DeleteOne")]
        public bool Delete(int idcours)
        {
            CourDto CourDto = new CourDto();
            var result = CourDto.DeleteCour(_configuration, idcours);
            return result;
        }
    }
}
