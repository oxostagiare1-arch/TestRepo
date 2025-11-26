using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

namespace CA_Notes.Domain.Services
{
    public class CourService : ICourRepository
    {
        private readonly string _connectionString;
        private CA_Notes.Infrastructure.ESP _spAccessor;

        public CourService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _spAccessor = new Infrastructure.ESP(_connectionString);
        }

        public CourEntity Add(CourEntity cour)
        {
            try
            {
                SqlParameter pNomCours = new SqlParameter("@NomCours", cour.NomCours);
                SqlParameter pIdProfesseur = new SqlParameter("@IdProfesseur", cour.IdProfesseur);

                SqlParameter[] addParams = new SqlParameter[] { pNomCours, pIdProfesseur };

                DataTable dt = _spAccessor.ExecuteStoredProcedure("AjouterCour", addParams);

                if (dt != null && dt.Rows.Count == 1)
                {
                    CourEntity result = new CourEntity();
                    result = cour;
                    result.IdCours = (int)dt.Rows[0]["IdCours"];
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return new CourEntity();
        }
        public CourEntity Edit(CourEntity cour)
        {
            SqlParameter pIdCours = new SqlParameter("IdCours", cour.IdCours);
            SqlParameter pNomCours = new SqlParameter("NomCours", cour.NomCours);
            SqlParameter pIdProfesseur = new SqlParameter("IdProfesseur", cour.IdProfesseur);

            try
            {
                SqlParameter[] setParams = new SqlParameter[] { pIdCours, pNomCours, pIdProfesseur };

                DataTable dtEdit = _spAccessor.ExecuteStoredProcedure("ModifierCour", setParams);
                if (dtEdit != null && dtEdit.Rows.Count == 1)
                {
                    CourEntity result = new CourEntity();
                    result.IdCours = (int)dtEdit.Rows[0]["IdCours"];
                    result.NomCours = dtEdit.Rows[0]["NomCours"].ToString();
                    result.IdProfesseur = (int)dtEdit.Rows[0]["IdProfesseur"];

                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return new CourEntity();
        }

        public bool Delete(CourEntity cour)
        {
            SqlParameter pIdCours = new SqlParameter("IdCours", cour.IdCours);

            try
            {
                SqlParameter[] deleteParams = new SqlParameter[] { pIdCours };

                DataTable dtDelete = _spAccessor.ExecuteStoredProcedure("SupprimerCour", deleteParams);
                //if (dtDelete != null && dtDelete.Rows.Count == 1)
                //{
                //    bool result = (bool)dtDelete.Rows[0]["Result"];
                    return true;
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return false;
        }

        public IEnumerable<CourEntity> ListAll()
        {
            List<CourEntity> result = new List<CourEntity>();

            try
            {
                DataTable dt = _spAccessor.ExecuteStoredProcedure("AfficherCours", null);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CourEntity courEntity = new CourEntity(
                            (int)dr["IdCours"],
                            dr["NomCours"].ToString(),
                            (int)dr["IdProfesseur"]
                        );

                        result.Add(courEntity);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public CourEntity ListCour(int idCour)
        {
            try
            {
                var allCours = this.ListAll();
                return allCours.FirstOrDefault(x => x.IdCours == idCour) ?? new CourEntity();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return new CourEntity();
        }
    }
}
