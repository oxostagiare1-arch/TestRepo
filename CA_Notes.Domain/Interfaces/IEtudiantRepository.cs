using CA_Notes.Domain.Entities;

namespace CA_Notes.Domain.Interfaces
{
    public interface IEtudiantRepository
    {
        EtudiantEntity Add(EtudiantEntity etudiant);
        EtudiantEntity Edit(EtudiantEntity etudiant);
        IEnumerable<EtudiantEntity> ListAll();
        EtudiantEntity ListEtudiant(int idetudiant);
        bool Delete(EtudiantEntity etudiant);
    }
}
