using CA_Notes.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CA_Notes.ApiV3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EtudiantController : ControllerBase
    {
        private readonly string _defaultConnection;
        private readonly IConfiguration _configuration;

        public EtudiantController(IConfiguration configuration)
        {
            _defaultConnection = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }

        // GET: Etudiant/getAll
        [HttpGet]
        [Route("[controller]/getAll")]
        public List<EtudiantDto> Index()
        {
            EtudiantDto etudiantDto = new EtudiantDto();
            var result = etudiantDto.GetAllEtudiantsByQuery(_configuration);

            return result.ToList();
        }

        // GET: Etudiant/getAll
        [HttpGet]
        [Route("[controller]/getAllByName/{name}")]
        public List<EtudiantDto> DetailsName(string name)
        {
            EtudiantDto etudiantDto = new EtudiantDto();
            var result = etudiantDto.GetAllEtudiantsNameByQuery(_configuration,name);

            return result.ToList();
        }

        // GET: Etudiant/getOne?id=123
        [HttpGet]
        [Route("[controller]/getOne")]
        public EtudiantDto Details(int id)
        {
            EtudiantDto etudiantDto = new EtudiantDto();
            var result = etudiantDto.GetOneEtudiant(_configuration, id);
            return result;
        }
        [HttpPost]
        [Route("[controller]/createOne")]
        public EtudiantDto Create(string nom, string prenom, DateOnly datenaissance, int idclasse)
        {
            EtudiantDto etudiantDto = new EtudiantDto();
            var result = etudiantDto.AddEtudiant(_configuration, nom, prenom, datenaissance, idclasse);
            return result;
        }
        [HttpPut]
        [Route("[controller]/editOne")]
        public EtudiantDto Edit(int idetudiant, string nom, string prenom, DateOnly datenaissance, int idclasse)
        {
            EtudiantDto etudiantDto = new EtudiantDto();
            var result = etudiantDto.EditEtudiant(_configuration, idetudiant, nom, prenom, datenaissance, idclasse);
            return result;
        }
        [HttpDelete]
        [Route("[controller]/DeleteOne")]
        public bool Delete(int idetudiant)
        {
            EtudiantDto EtudiantDto = new EtudiantDto();
            var result = EtudiantDto.DeleteOneEtudiant(_configuration, idetudiant);
            return result;
        }
    }
}
