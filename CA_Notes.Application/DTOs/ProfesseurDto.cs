using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Services;
using Microsoft.Extensions.Configuration;

namespace CA_Notes.Application.DTOs
{
    public class ProfesseurDto
    {
        public int IdProfesseur { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Specialite { get; set; }

        public List<ProfesseurDto> GetAllProfesseurs(IConfiguration cnf)
        {
            List<ProfesseurDto> result = new List<ProfesseurDto>();
            try
            {
                ProfesseurService svc = new ProfesseurService(cnf);
                var listAll = svc.ListAll();

                foreach (var current in listAll)
                {
                    var professeurDto = new ProfesseurDto();
                    professeurDto.IdProfesseur = current.IdProfesseur;
                    professeurDto.Nom = current.Nom;
                    professeurDto.Prenom = current.Prenom;
                    professeurDto.Specialite = current.Specialite;

                    result.Add(professeurDto);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public ProfesseurDto GetOneProfesseur(IConfiguration cnf, int id)
        {
            ProfesseurDto result = new ProfesseurDto();
            try
            {
                ProfesseurService svc = new ProfesseurService(cnf);
                var current = svc.ListProfesseur(id);

                result.IdProfesseur = current.IdProfesseur;
                result.Nom = current.Nom;
                result.Prenom = current.Prenom;
                result.Specialite = current.Specialite;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }
        public ProfesseurDto AddProfesseur(IConfiguration cnf, string Nom, string Prenom, string Specialite)
        {
            ProfesseurDto result = new ProfesseurDto();
            try
            {
                ProfesseurService svc = new ProfesseurService(cnf);
                ProfesseurEntity param = new ProfesseurEntity(0, Nom, Prenom, Specialite);

                var listone = svc.Add(param);
                result.IdProfesseur = listone.IdProfesseur;
                result.Nom = listone.Nom;
                result.Prenom = listone.Prenom;
                result.Specialite = listone.Specialite;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        public ProfesseurDto EditProfesseur(IConfiguration cnf, int IdProfesseur, string Nom, string Prenom, string Specialite)
        {
            ProfesseurDto result = new ProfesseurDto();
            try
            {
                ProfesseurService svc = new ProfesseurService(cnf);
                ProfesseurEntity param = new ProfesseurEntity(IdProfesseur, Nom, Prenom, Specialite);

                var listone = svc.Edit(param);
                result.IdProfesseur = listone.IdProfesseur;
                result.Nom = listone.Nom;
                result.Prenom = listone.Prenom;
                result.Specialite = listone.Specialite;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        public bool DeleteProfesseur(IConfiguration cnf, int IdProfesseur)
        {
            bool result = false;
            try
            {
                ProfesseurService svc = new ProfesseurService(cnf);
                ProfesseurEntity param = new ProfesseurEntity(IdProfesseur, "", "", "");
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


