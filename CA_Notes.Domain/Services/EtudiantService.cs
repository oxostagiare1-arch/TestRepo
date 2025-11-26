using Azure.Core;
using CA_Notes.Domain.Entities;
using CA_Notes.Domain.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

namespace CA_Notes.Domain.Services
{

    public class EtudiantService : IEtudiantRepository
    {
        private readonly string _connectionString;
        private CA_Notes.Infrastructure.ESP _spAccessor;

        public EtudiantService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _spAccessor = new Infrastructure.ESP(_connectionString);
        }

        public EtudiantEntity Add(EtudiantEntity etudiant)
        {
            try
            {
                SqlParameter pNom = new SqlParameter("@Nom", etudiant.Nom);
                SqlParameter pPrenom = new SqlParameter("@Prenom", etudiant.Prenom);
                SqlParameter pDateNaissance = new SqlParameter("@DateNaissance", etudiant.DateNaissance);
                SqlParameter pIdClasse = new SqlParameter("@IdClasse", etudiant.IdClasse);


                SqlParameter[] addParams = new SqlParameter[] { pNom, pPrenom, pDateNaissance, pIdClasse };

                DataTable dt = _spAccessor.ExecuteStoredProcedure("AjouterEtudiant", addParams);

                if (dt != null && dt.Rows.Count == 1)
                {
                    EtudiantEntity result = new EtudiantEntity();
                    result = etudiant;
                    result.IdEtudiant = (int)dt.Rows[0]["IdEtudiant"];
                    return result;
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new EtudiantEntity();

        }

        //public EtudiantEntity Edit(EtudiantEntity etudiant)
        //{
        //    SqlParameter pIdEtudiant = new SqlParameter("IdEtudiant", etudiant.IdEtudiant);
        //    SqlParameter pNom = new SqlParameter("Nom", etudiant.Nom);
        //    SqlParameter pPrenom = new SqlParameter("Prenom", etudiant.Prenom);
        //    SqlParameter pDateNaissance = new SqlParameter("DateNaissance", etudiant.DateNaissance);
        //    SqlParameter pIdClasse = new SqlParameter("IdClasse", etudiant.IdClasse);


        //    try
        //    {
        //        SqlParameter[] setParams = new SqlParameter[] { pIdEtudiant, pNom, pPrenom, pDateNaissance, pIdClasse };

        //        DataTable dtEdit = _spAccessor.ExecuteStoredProcedure("ModifierEtudiant", setParams);
        //        if (dtEdit != null && dtEdit.Rows.Count == 1)
        //        {
        //            EtudiantEntity result = new EtudiantEntity();
        //            result.IdEtudiant = (int)dtEdit.Rows[0]["IdEtudiant"];
        //            result.Nom = dtEdit.Rows[0]["Nom"].ToString();
        //            result.Prenom = dtEdit.Rows[0]["Prenom"].ToString();
        //            result.DateNaissance = DateOnly.FromDateTime((DateTime)dtEdit.Rows[0]["DateNaissance"]);
        //            result.IdClasse = (int)dtEdit.Rows[0]["IdClasse"];


        //            return result;
        //        }
        //    }
        //    catch (Exception ex) { Console.WriteLine(ex.Message); }

        //    return new EtudiantEntity();
        //}
        public EtudiantEntity Edit(EtudiantEntity etudiant)
        {
            SqlParameter pIdEtudiant = new SqlParameter("IdEtudiant", etudiant.IdEtudiant);
            SqlParameter pNom = new SqlParameter("Nom", etudiant.Nom);
            SqlParameter pPrenom = new SqlParameter("Prenom", etudiant.Prenom);
            SqlParameter pDateNaissance = new SqlParameter("DateNaissance", etudiant.DateNaissance.ToDateTime(new TimeOnly(0, 0)));
            SqlParameter pIdClasse = new SqlParameter("IdClasse", etudiant.IdClasse);

            try
            {
                SqlParameter[] setParams = new SqlParameter[] { pIdEtudiant, pNom, pPrenom, pDateNaissance, pIdClasse };

                DataTable dtEdit = _spAccessor.ExecuteStoredProcedure("ModifierEtudiant", setParams);
                if (dtEdit != null && dtEdit.Rows.Count == 1)
                {
                    DataRow row = dtEdit.Rows[0];
                    return new EtudiantEntity
                    {
                        IdEtudiant = (int)row["IdEtudiant"],
                        Nom = row["Nom"].ToString(),
                        Prenom = row["Prenom"].ToString(),
                        DateNaissance = DateOnly.FromDateTime((DateTime)row["DateNaissance"]),
                        IdClasse = (int)row["IdClasse"]
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return null; // return null if edit failed
        }

        public bool Delete(EtudiantEntity etudiant)
        {
            SqlParameter pIdEtudiant = new SqlParameter("IdEtudiant", etudiant.IdEtudiant);
            //SqlParameter pNom = new SqlParameter("Nom", etudiant.Nom);
            //SqlParameter pPrenom = new SqlParameter("Prenom", etudiant.Prenom);
            //SqlParameter pDateNaissance = new SqlParameter("DateNaissance", etudiant.DateNaissance);
            //SqlParameter pIdClasse = new SqlParameter("IdClasse", etudiant.IdClasse);

            try
            {

                SqlParameter[] deleteParam = new SqlParameter[] { pIdEtudiant };

                DataTable dtDelete = _spAccessor.ExecuteStoredProcedure("SupprimerEtudiant", deleteParam);
                    return true;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return false;
        }

        public IEnumerable<EtudiantEntity> ListAll()
        {
            List<EtudiantEntity> result = new List<EtudiantEntity>();
            try
            {
                //result.Add(new EtudiantEntity(1, "TEST", "TEST"));
                DataTable dt = _spAccessor.ExecuteStoredProcedure("AfficherEtudiants", null);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EtudiantEntity etudiantEntity = new EtudiantEntity(
                            (int)dr["IdEtudiant"],
                            dr["Nom"].ToString(),
                            dr["Prenom"].ToString(),
                            DateOnly.FromDateTime((DateTime)dr["DateNaissance"]),
                            (int)dr["IdClasse"]);
                        result.Add(etudiantEntity);
                    }

                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public IEnumerable<EtudiantEntity> ListAllByQuery()
        {
            List<EtudiantEntity> result = new List<EtudiantEntity>();
            try
            {
                //result.Add(new EtudiantEntity(1, "TEST", "TEST"));
                DataTable dt = _spAccessor.ExecuteQuery("SELECT * FROM Etudiants", null);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EtudiantEntity etudiantEntity = new EtudiantEntity(
                            (int)dr["IdEtudiant"],
                            dr["Nom"].ToString(),
                            dr["Prenom"].ToString(),
                            DateOnly.FromDateTime((DateTime)dr["DateNaissance"]),
                            (int)dr["IdClasse"]);
                        result.Add(etudiantEntity);
                    }

                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }
        public IEnumerable<EtudiantEntity> ListAllByNameQuery(string name)
        {
            SqlParameter EtudiantName = new SqlParameter("Name", name);
            List<EtudiantEntity> result = new List<EtudiantEntity>();
            try
            {
                SqlParameter[] Param = new SqlParameter[] { EtudiantName };
                //result.Add(new EtudiantEntity(1, "TEST", "TEST"));
                DataTable dt = _spAccessor.ExecuteQuery("SELECT * FROM Etudiants WHERE nom like '%' +@Name+ '%'", Param);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EtudiantEntity etudiantEntity = new EtudiantEntity(
                            (int)dr["IdEtudiant"],
                            dr["Nom"].ToString(),
                            dr["Prenom"].ToString(),
                            DateOnly.FromDateTime((DateTime)dr["DateNaissance"]),
                            (int)dr["IdClasse"]);
                        result.Add(etudiantEntity);
                    }

                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return result;
        }

        public EtudiantEntity ListEtudiant(int idetudiant)
        {
            //SqlParameter pId = new SqlParameter("Id", id);

            try
            {
                //return new EtudiantEntity(1, "TEST", "TEST");
                var allEtudiants = this.ListAll();
                if (allEtudiants.Count() > 0 && allEtudiants.Where(x => x.IdEtudiant == idetudiant).Count() > 0)
                {
                    return allEtudiants.Where(x => x.IdEtudiant == idetudiant).FirstOrDefault();
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return new EtudiantEntity();
        }
    }

}
