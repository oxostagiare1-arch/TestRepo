using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Services;
using Microsoft.Extensions.Configuration;

namespace CA_Notes.Application.DTOs
{
    public class CourDto
    {
        public int IdCours { get; set; }
        public string NomCours { get; set; }
        public int IdProfesseur { get; set; }

        public List<CourDto> GetAllCours(IConfiguration cnf)
        {
            List<CourDto> result = new List<CourDto>();
            try
            {
                CourService svc = new CourService(cnf);
                var listAll = svc.ListAll();
                foreach (var current in listAll)
                {
                    var courDto = new CourDto();
                    courDto.IdCours = current.IdCours;
                    courDto.NomCours = current.NomCours;
                    courDto.IdProfesseur = current.IdProfesseur;
                    result.Add(courDto);
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public CourDto GetOneCour(IConfiguration cnf, int id)
        {
            CourDto result = new CourDto();
            try
            {
                CourService svc = new CourService(cnf);
                var listone = svc.ListCour(id);
                result.IdCours = listone.IdCours;
                result.NomCours = listone.NomCours;
                result.IdProfesseur = listone.IdProfesseur;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;

        }

        public CourDto AddCour(IConfiguration cnf, string NomCours, int IdProfesseur)
        {
            CourDto result = new CourDto();
            try
            {
                CourService svc = new CourService(cnf);
                CourEntity param = new CourEntity(0, NomCours, IdProfesseur);

                var listone = svc.Add(param);
                result.IdCours = listone.IdCours;
                result.NomCours = listone.NomCours;
                result.IdProfesseur = listone.IdProfesseur;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public CourDto EditCour(IConfiguration cnf, int IdCours, string NomCours, int IdProfesseur)
        {
            CourDto result = new CourDto();
            try
            {
                CourService svc = new CourService(cnf);
                CourEntity param = new CourEntity(IdCours, NomCours, IdProfesseur);

                var listone = svc.Edit(param);
                result.IdCours = listone.IdCours;
                result.NomCours = listone.NomCours;
                result.IdProfesseur = listone.IdProfesseur;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public bool DeleteCour(IConfiguration cnf, int IdCours)
        {
            bool result = false;
            try
            {
                CourService svc = new CourService(cnf);
                CourEntity param = new CourEntity(IdCours, "", 0);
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