using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

namespace CA_Notes.Domain.Services
{
    public class NoteService : INoteRepository
    {
        private readonly string _connectionString;
        private readonly CA_Notes.Infrastructure.ESP _spAccessor;

        public NoteService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _spAccessor = new Infrastructure.ESP(_connectionString);
        }

        public NoteEntity Add(NoteEntity note)
        {
            try
            {
                SqlParameter pIdEtudiant = new SqlParameter("@IdEtudiant", note.IdEtudiant);
                SqlParameter pIdCours = new SqlParameter("@IdCours", note.IdCours);
                SqlParameter pNote = new SqlParameter("@Note", note.Note);

                SqlParameter[] addParams = new SqlParameter[]
                {
                    pIdEtudiant,
                    pIdCours,
                    pNote
                };

                DataTable dt = _spAccessor.ExecuteStoredProcedure("AjouterNote", addParams);

                if (dt != null && dt.Rows.Count == 1)
                {
                    NoteEntity result = new NoteEntity();
                    result = note;
                    result.IdNote = (int)dt.Rows[0]["IdNote"];

                    return result;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new NoteEntity();
        }

        public NoteEntity Edit(NoteEntity note)
        {
            SqlParameter pIdNote = new SqlParameter("IdNote", note.IdNote);
            SqlParameter pIdEtudiant = new SqlParameter("IdEtudiant", note.IdEtudiant);
            SqlParameter pIdCours = new SqlParameter("IdCours", note.IdCours);
            SqlParameter pNote = new SqlParameter("Note", note.Note);

            try
            {
                SqlParameter[] setParams = new SqlParameter[]
                {
                    pIdNote,
                    pIdEtudiant,
                    pIdCours,
                    pNote
                };

                DataTable dtEdit = _spAccessor.ExecuteStoredProcedure("ModifierNote", setParams);

                if (dtEdit != null && dtEdit.Rows.Count == 1)
                {
                    NoteEntity result = new NoteEntity();
                    result.IdNote = (int)dtEdit.Rows[0]["IdNote"];
                    result.IdEtudiant = (int)dtEdit.Rows[0]["IdEtudiant"];
                    result.IdCours = (int)dtEdit.Rows[0]["IdCours"];
                    result.Note = Convert.ToSingle(dtEdit.Rows[0]["Note"]);

                    return result;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new NoteEntity();
        }

        public bool Delete(NoteEntity note)
        {
            SqlParameter pIdNote = new SqlParameter("IdNote", note.IdNote);

            try
            {
                SqlParameter[] deleteParams = new SqlParameter[] { pIdNote };

                DataTable dtDelete = _spAccessor.ExecuteStoredProcedure("SupprimerNote", deleteParams);

                    return true;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return false;
        }

        public IEnumerable<NoteEntity> ListAll()
        {
            List<NoteEntity> result = new List<NoteEntity>();

            try
            {
                DataTable dt = _spAccessor.ExecuteStoredProcedure("AfficherNotes", null);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        NoteEntity note = new NoteEntity(
                            (int)dr["IdNote"],
                            (int)dr["IdEtudiant"],
                            (int)dr["IdCours"],
                            Convert.ToSingle(dr["Note"])
                        );

                        result.Add(note);
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }

        public NoteEntity ListNote(int idnote)
        {
            try
            {
                var allNotes = this.ListAll();

                if (allNotes.Any(x => x.IdNote == idnote))
                {
                    return allNotes.FirstOrDefault(x => x.IdNote == idnote);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new NoteEntity();
        }
    }
}
