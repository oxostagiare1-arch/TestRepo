using CA_Notes.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CA_Notes.ApiV3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly string _defaultConnection;
        private readonly IConfiguration _configuration;

        public NoteController(IConfiguration configuration)
        {
            _defaultConnection = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }

        // GET: Note/getAll
        [HttpGet]
        [Route("[controller]/getAll")]
        public List<NoteDto> Index()
        {
            NoteDto noteDto = new NoteDto();
            var result = noteDto.GetAllNotes(_configuration);

            return result.ToList();
        }

        // GET: Note/getOne?id=123
        [HttpGet]
        [Route("[controller]/getOne")]
        public NoteDto Details(int id)
        {
            NoteDto noteDto = new NoteDto();
            var result = noteDto.GetOneNote(_configuration, id);
            return result;
        }
        // GET: NoteController/Create
        [HttpPost]
        [Route("[controller]/createOne")]
        public NoteDto Create(int idetudiant, int idcours, float note)
        {
            NoteDto noteDto = new NoteDto();
            var result = noteDto.AddNote(_configuration, idetudiant, idcours, note);
            return result;
        }
        [HttpPut]
        [Route("[controller]/editOne")]
        public NoteDto Edit(int idnote, int idetudiant, int idcours, float note)
        {
            NoteDto etudiantDto = new NoteDto();
            var result = etudiantDto.EditNote(_configuration, idnote, idetudiant, idcours, note);
            return result;
        }
        [HttpDelete]
        [Route("[controller]/DeleteOne")]
        public bool Delete(int idnote)
        {
            NoteDto NoteDto = new NoteDto();
            var result = NoteDto.DeleteNote(_configuration, idnote);
            return result;
        }
    }
}