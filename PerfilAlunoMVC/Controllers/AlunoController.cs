using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PerfilAlunoMVC.Models;
namespace SeuProjeto.Controllers
{
    public class AlunoController : Controller
    {
        // GET: /Aluno
        public ActionResult Index()
        {
            ViewBag.Nome = "João Silva";
            ViewBag.Curso = "Análise e Desenvolvimento de Sistemas";
            ViewBag.Semestre = "3º Semestre";

            return View();
        }

        // GET: /Aluno/Detalhes/1
        public ActionResult Detalhes(int id)
        {
            ViewBag.Id = id;

            if (id == 1)
            {
                ViewBag.Nome = "João Silva";
                ViewBag.Curso = "ADS";
                ViewBag.Semestre = "3º";
            }
            else if (id == 2)
            {
                ViewBag.Nome = "Maria Souza";
                ViewBag.Curso = "Ciência da Computação";
                ViewBag.Semestre = "5º";
            }
            else
            {
                ViewBag.Nome = "Aluno não encontrado";
                ViewBag.Curso = "-";
                ViewBag.Semestre = "-";
            }

            return View();
        }
    }
}
