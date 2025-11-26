using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Services;
using Microsoft.Extensions.Configuration;

namespace CA_Notes.Application.DTOs
{
    public class EtudiantDto
    {
        public int IdEtudiant { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateOnly DateNaissance { get; set; }
        public int IdClasse { get; set; }

        public List<EtudiantDto> GetAllEtudiants(IConfiguration cnf)
        {
            List<EtudiantDto> result = new List<EtudiantDto>();
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                var listAll = svc.ListAll();
                foreach (var current in listAll)
                {
                    var etudiantDto = new EtudiantDto();
                    etudiantDto.IdEtudiant = current.IdEtudiant;
                    etudiantDto.Nom = current.Nom;
                    etudiantDto.Prenom = current.Prenom;
                    etudiantDto.DateNaissance = current.DateNaissance;
                    etudiantDto.IdClasse = current.IdClasse;
                    result.Add(etudiantDto);
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public List<EtudiantDto> GetAllEtudiantsByQuery(IConfiguration cnf)
        {
            List<EtudiantDto> result = new List<EtudiantDto>();
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                var listAll = svc.ListAllByQuery();
                foreach (var current in listAll)
                {
                    var etudiantDto = new EtudiantDto();
                    etudiantDto.IdEtudiant = current.IdEtudiant;
                    etudiantDto.Nom = current.Nom;
                    etudiantDto.Prenom = current.Prenom;
                    etudiantDto.DateNaissance = current.DateNaissance;
                    etudiantDto.IdClasse = current.IdClasse;
                    result.Add(etudiantDto);
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public List<EtudiantDto> GetAllEtudiantsNameByQuery(IConfiguration cnf, string name)
        {
            List<EtudiantDto> result = new List<EtudiantDto>();
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                var listAll = svc.ListAllByNameQuery(name);
                foreach (var current in listAll)
                {
                    var etudiantDto = new EtudiantDto();
                    etudiantDto.IdEtudiant = current.IdEtudiant;
                    etudiantDto.Nom = current.Nom;
                    etudiantDto.Prenom = current.Prenom;
                    etudiantDto.DateNaissance = current.DateNaissance;
                    etudiantDto.IdClasse = current.IdClasse;
                    result.Add(etudiantDto);
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public EtudiantDto GetOneEtudiant(IConfiguration cnf, int id)
        {
            EtudiantDto result = new EtudiantDto();
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                var listone = svc.ListEtudiant(id);
                result.IdEtudiant = listone.IdEtudiant;
                result.Nom = listone.Nom;
                result.Prenom = listone.Prenom;
                result.DateNaissance = listone.DateNaissance;
                result.IdClasse = listone.IdClasse;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;

        }
        public EtudiantDto AddEtudiant(IConfiguration cnf, string nom, string prenom, DateOnly datenaissance, int idclasse)
        {
            EtudiantDto result = new EtudiantDto();
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                EtudiantEntity param = new EtudiantEntity(0, nom, prenom, datenaissance, idclasse);

                var listone = svc.Add(param);
                result.IdEtudiant = listone.IdEtudiant;
                result.Nom = listone.Nom;
                result.Prenom = listone.Prenom;
                result.DateNaissance = listone.DateNaissance;
                result.IdClasse = listone.IdClasse;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public EtudiantDto EditEtudiant(IConfiguration cnf, int idetudiant, string nom, string prenom, DateOnly datenaissance, int idclasse)
        {
            EtudiantDto result = new EtudiantDto();
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                EtudiantEntity param = new EtudiantEntity(idetudiant, nom, prenom, datenaissance, idclasse);

                var listone = svc.Edit(param);
                result.IdEtudiant = listone.IdEtudiant;
                result.Nom = listone.Nom;
                result.Prenom = listone.Prenom;
                result.DateNaissance = listone.DateNaissance;
                result.IdClasse = listone.IdClasse;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public bool DeleteOneEtudiant(IConfiguration cnf, int IdEtudiant)
        {
            bool result = false;
            try
            {
                EtudiantService svc = new EtudiantService(cnf);
                DateOnly today = DateOnly.FromDateTime(DateTime.Now); // convert

                EtudiantEntity param = new EtudiantEntity(IdEtudiant, "", "", today, 0);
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

