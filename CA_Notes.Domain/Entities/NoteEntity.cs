namespace CA_Notes.Domain.Entities
{
    public class NoteEntity
    {
        public NoteEntity()
        {
            this.IdNote = 0;
            this.IdEtudiant = 0;
            this.IdCours = 0;
            this.Note = 0;
        }

        public NoteEntity(int idnote, int idetudiant, int idcours, float note)
        {
            this.IdNote = idnote;
            this.IdEtudiant = idetudiant;
            this.IdCours = idcours;
            this.Note = note;
        }

        public int IdNote { get; set; }
        public int IdEtudiant { get; set; }
        public int IdCours { get; set; }
        public float Note { get; set; }
    }
}