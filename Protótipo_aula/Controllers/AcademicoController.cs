using Microsoft.AspNetCore.Mvc;
using Protótipo_aula.Models;
using System.Security.Cryptography.X509Certificates;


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
            var nextId = alunos.Any() ? alunos.Max(a => a.Id) + 1 : 1;
            aluno.Id = nextId;
            alunos.Add(aluno);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            return View(alunos.Where(A => A.Id == id).FirstOrDefault());

        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Edit(Aluno aluno)
        { 
            alunos.Remove(alunos.Where(A => A.Id == aluno.Id).FirstOrDefault());
            alunos.Add(aluno);
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            return View(alunos.Where(A => A.Id == id).FirstOrDefault());

        }

        public IActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            return View(alunos.Where(A => A.Id == id).FirstOrDefault());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Delete(Aluno aluno)
        {

            alunos.Remove(alunos.Where(A => A.Id == aluno.Id).FirstOrDefault());
            return RedirectToAction("Index");


        }





    }
}



