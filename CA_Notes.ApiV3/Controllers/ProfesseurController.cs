using CA_Notes.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CA_Notes.ApiV3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProfesseurController : ControllerBase
    {
        private readonly string _defaultConnection;
        private readonly IConfiguration _configuration;

        public ProfesseurController(IConfiguration configuration)
        {
            _defaultConnection = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }

        // GET: Professeur/getAll
        [HttpGet]
        [Route("[controller]/getAll")]
        public List<ProfesseurDto> Index()
        {
            ProfesseurDto ProfesseurDto = new ProfesseurDto();
            var result = ProfesseurDto.GetAllProfesseurs(_configuration);

            return result.ToList();
        }

        // GET: Professeur/getOne?id=123
        [HttpGet]
        [Route("[controller]/getOne")]
        public ProfesseurDto Details(int id)
        {
            ProfesseurDto ProfesseurDto = new ProfesseurDto();
            var result = ProfesseurDto.GetOneProfesseur(_configuration, id);
            return result;
        }
        // GET: ProfesseurController/Create
        [HttpPost]
        [Route("[controller]/createOne")]
        public ProfesseurDto Create(string nom, string prenom, string specialite)
        {
            ProfesseurDto professeurDto = new ProfesseurDto();
            var result = professeurDto.AddProfesseur(_configuration, nom, prenom, specialite);
            return result;
        }
        [HttpPut]
        [Route("[controller]/editOne")]
        public ProfesseurDto Edit(int idprofesseur, string nom, string prenom, string specialite)
        {
            ProfesseurDto professeurDto = new ProfesseurDto();
            var result = professeurDto.EditProfesseur(_configuration, idprofesseur, nom, prenom, specialite);
            return result;
        }
        [HttpDelete]
        [Route("[controller]/DeleteOne")]
        public bool Delete(int idprofesseur)
        {
            ProfesseurDto professeurDto = new ProfesseurDto();
            var result = professeurDto.DeleteProfesseur(_configuration, idprofesseur);
            return result;
        }
    }
}