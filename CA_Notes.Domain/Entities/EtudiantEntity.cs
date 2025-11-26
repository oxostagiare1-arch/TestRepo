namespace CA_Notes.Domain.Entities
{
    public class EtudiantEntity
    {
        public EtudiantEntity()
        {
            this.IdEtudiant = 0;
            this.Nom = "";
            this.Prenom = "";
            this.DateNaissance = DateOnly.MinValue;
            this.IdClasse = 0;
        }

        public EtudiantEntity(int idetudiant, string nom, string prenom, DateOnly datenaissance, int idclasse)
        {
            this.IdEtudiant = idetudiant;
            this.Nom = nom;
            this.Prenom = prenom;
            this.DateNaissance = datenaissance;
            this.IdClasse = idclasse;
        }

        public int IdEtudiant { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateOnly DateNaissance { get; set; }
        public int IdClasse { get; set; }
    }
}
