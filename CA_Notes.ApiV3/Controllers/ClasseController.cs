using CA_Notes.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;

namespace CA_Notes.ApiV3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClasseController : ControllerBase
    {
        private readonly string _defaultConnection;
        private readonly IConfiguration _configuration;

        public ClasseController(IConfiguration configuration)
        {
            _defaultConnection = configuration.GetConnectionString("DefaultConnection");
            _configuration = configuration;
        }

        // GET: ClasseController
        [HttpGet]
        [Route("[controller]/getAll")]
        public List<ClasseDto> Index()
        {
            ClasseDto classeDto = new ClasseDto();
            var result = classeDto.GetAllClasses(_configuration);

            return result.ToList();
        }

        // GET: ClasseController/Details/5
        [HttpGet]
        [Route("[controller]/getOne")]
        public ClasseDto Details(int idclasse)
        {
            ClasseDto classeDto = new ClasseDto();
            var result = classeDto.GetOneClasse(_configuration, idclasse);
            return result;
        }

        // GET: ClasseController/Create
        [HttpPost]
        [Route("[controller]/createOne")]
        public ClasseDto Create(string nom, string niveau)
        {
            ClasseDto classeDto = new ClasseDto();
            var result = classeDto.AddClasse(_configuration, nom, niveau);
            return result;
        }

        [HttpPut]
        [Route("[controller]/editOne")]
        public ClasseDto Edit(int idclasse, string nom, string niveau)
        {
            ClasseDto classeDto = new ClasseDto();
            var result = classeDto.EditClasse(_configuration, idclasse, nom, niveau);
            return result;
        }

        [HttpDelete]
        [Route("Classe/DeleteOne")]
        public bool Delete(int idclasse)
        {
            ClasseDto classeDto = new ClasseDto();
            var result = classeDto.DeleteClasse(_configuration, idclasse);
            return result;
        }

        // POST: ClasseController/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // GET: ClasseController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        // POST: ClasseController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // GET: ClasseController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: ClasseController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}
