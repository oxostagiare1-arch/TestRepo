using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

namespace CA_Notes.Domain.Services
{
    public class ProfesseurService : IProfesseurRepository
    {
        private readonly string _connectionString;
        private readonly CA_Notes.Infrastructure.ESP _spAccessor;

        public ProfesseurService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _spAccessor = new Infrastructure.ESP(_connectionString);
        }

        public ProfesseurEntity Add(ProfesseurEntity professeur)
        {
            try
            {
                SqlParameter pNom = new SqlParameter("@Nom", professeur.Nom);
                SqlParameter pPrenom = new SqlParameter("@Prenom", professeur.Prenom);
                SqlParameter pSpecialite = new SqlParameter("@Specialite", professeur.Specialite);

                SqlParameter[] addParams = new SqlParameter[]
                {
                    pNom,
                    pPrenom,
                    pSpecialite
                };

                DataTable dt = _spAccessor.ExecuteStoredProcedure("AjouterProfesseur", addParams);

                if (dt != null && dt.Rows.Count == 1)
                {
                    ProfesseurEntity result = new ProfesseurEntity();
                    result = professeur;
                    result.IdProfesseur = (int)dt.Rows[0]["IdProfesseur"];
                    return result;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new ProfesseurEntity();
        }

        public ProfesseurEntity Edit(ProfesseurEntity professeur)
        {
            SqlParameter pIdProfesseur = new SqlParameter("IdProfesseur", professeur.IdProfesseur);
            SqlParameter pNom = new SqlParameter("Nom", professeur.Nom);
            SqlParameter pPrenom = new SqlParameter("Prenom", professeur.Prenom);
            SqlParameter pSpecialite = new SqlParameter("Specialite", professeur.Specialite);

            try
            {
                SqlParameter[] setParams = new SqlParameter[]
                {
                    pIdProfesseur,
                    pNom,
                    pPrenom,
                    pSpecialite
                };

                DataTable dtEdit = _spAccessor.ExecuteStoredProcedure("ModifierProfesseur", setParams);

                if (dtEdit != null && dtEdit.Rows.Count == 1)
                {
                    ProfesseurEntity result = new ProfesseurEntity();
                    result.IdProfesseur = (int)dtEdit.Rows[0]["IdProfesseur"];
                    result.Nom = dtEdit.Rows[0]["Nom"].ToString();
                    result.Prenom = dtEdit.Rows[0]["Prenom"].ToString();
                    result.Specialite = dtEdit.Rows[0]["Specialite"].ToString();
                    return result;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new ProfesseurEntity();
        }

        public bool Delete(ProfesseurEntity professeur)
        {
            SqlParameter pIdProfesseur = new SqlParameter("IdProfesseur", professeur.IdProfesseur);

            try
            {
                SqlParameter[] deleteParams = new SqlParameter[] { pIdProfesseur };

                DataTable dtDelete = _spAccessor.ExecuteStoredProcedure("SupprimerProfesseur", deleteParams);

                //if (dtDelete != null && dtDelete.Rows.Count == 1)
                //{
                //   bool result = (bool)dtDelete.Rows[0]["Result"];
                    return true;
                //}
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return false;
        }

        public IEnumerable<ProfesseurEntity> ListAll()
        {
            List<ProfesseurEntity> result = new List<ProfesseurEntity>();

            try
            {
                DataTable dt = _spAccessor.ExecuteStoredProcedure("AfficherProfesseurs", null);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProfesseurEntity prof = new ProfesseurEntity(
                            (int)dr["IdProfesseur"],
                            dr["Nom"].ToString(),
                            dr["Prenom"].ToString(),
                            dr["Specialite"].ToString()
                        );

                        result.Add(prof);
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }

        public ProfesseurEntity ListProfesseur(int idProfesseur)
        {
            try
            {
                var allProfs = this.ListAll();

                if (allProfs.Any(x => x.IdProfesseur == idProfesseur))
                {
                    return allProfs.FirstOrDefault(x => x.IdProfesseur == idProfesseur);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new ProfesseurEntity();
        }
    }
}
