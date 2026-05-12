using Microsoft.AspNetCore.Mvc;
using Protótipo_aula.Models;


namespace Protótipo_aula.Controllers
{
    public class AcademicoController : Controller
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
                new Aluno { Id = 1, Nome = "Peter Park", email="aranha@marvel.net", dataNascimento = new DateTime(1980, 10, 08) },

         };



        public IActionResult Index()
        {
            return View(alunos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Create(Aluno aluno)
        {
            aluno.Id = alunos.Count + 1;
            alunos.Add(aluno);
            return RedirectToAction("Index");
        }
        
    }
}
