using CA_Notes.Domain.Entities;

namespace CA_Notes.Domain.Interfaces
{
    public interface INoteRepository
    {
        NoteEntity Add(NoteEntity note);
        NoteEntity Edit(NoteEntity note);
        IEnumerable<NoteEntity> ListAll();
        NoteEntity ListNote(int idnote);
        bool Delete(NoteEntity note);
    }
}
