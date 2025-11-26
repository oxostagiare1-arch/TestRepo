using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Services;
using Microsoft.Extensions.Configuration;

namespace CA_Notes.Application.DTOs
{
    public class NoteDto
    {
        public int IdNote { get; set; }
        public int IdEtudiant { get; set; }
        public int IdCours { get; set; }
        public float Note { get; set; }

        public List<NoteDto> GetAllNotes(IConfiguration cnf)
        {
            List<NoteDto> result = new List<NoteDto>();
            try
            {
                NoteService svc = new NoteService(cnf);
                var listAll = svc.ListAll();
                foreach (var current in listAll)
                {
                    var noteDto = new NoteDto();
                    noteDto.IdNote = current.IdNote;
                    noteDto.IdEtudiant = current.IdEtudiant;
                    noteDto.IdCours = current.IdCours;
                    noteDto.Note = current.Note;
                    result.Add(noteDto);
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public NoteDto GetOneNote(IConfiguration cnf, int id)
        {
            NoteDto result = new NoteDto();
            try
            {
                NoteService svc = new NoteService(cnf);
                var listone = svc.ListNote(id);
                result.IdNote = listone.IdNote;
                result.IdEtudiant = listone.IdEtudiant;
                result.IdCours = listone.IdCours;
                result.Note = listone.Note;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;

        }
        public NoteDto AddNote(IConfiguration cnf, int idetudiant, int idcours, float note)
        {
            NoteDto result = new NoteDto();
            try
            {
                NoteService svc = new NoteService(cnf);
                NoteEntity param = new NoteEntity(0, idetudiant, idcours, note);

                var listone = svc.Add(param);
                result.IdNote = listone.IdNote;
                result.IdEtudiant = listone.IdEtudiant;
                result.IdCours = listone.IdCours;
                result.Note = listone.Note;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public NoteDto EditNote(IConfiguration cnf, int idnote, int idetudiant, int idcours, float note)
        {
            NoteDto result = new NoteDto();
            try
            {
                NoteService svc = new NoteService(cnf);
                NoteEntity param = new NoteEntity(idnote, idetudiant, idcours, note);

                var listone = svc.Edit(param);
                result.IdNote = listone.IdNote;
                result.IdEtudiant = listone.IdEtudiant;
                result.IdCours = listone.IdCours;
                result.Note = listone.Note;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public bool DeleteNote(IConfiguration cnf, int IdNote)
        {
            bool result = false;
            try
            {
                NoteService svc = new NoteService(cnf);
                NoteEntity param = new NoteEntity(IdNote, 0, 0, 0f);
                result = svc.Delete(param);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
    }
}
