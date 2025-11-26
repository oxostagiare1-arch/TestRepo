
namespace CA_Notes.Domain.Entities
{
    public class ProfesseurEntity
    {
        public ProfesseurEntity()
        {
            this.IdProfesseur = 0;
            this.Nom = "";
            this.Prenom = "";
            this.Specialite = "";
        }

        public ProfesseurEntity(int idprofesseur, string nom, string prenom, string Specialite)
        {
            this.IdProfesseur = idprofesseur;
            this.Nom = nom;
            this.Prenom = prenom;
            this.Specialite = Specialite;
        }

        public int IdProfesseur { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Specialite { get; set; }
    }
}
