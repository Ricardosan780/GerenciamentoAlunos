using Microsoft.AspNetCore.Mvc;
using GerenciamentoAlunos.Models;

namespace GerenciamentoAlunos.Controllers
{
    public class AlunoController : Controller
    {
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                ViewBag.MensagemSucesso = "Aluno cadastrado com sucesso usando Model Binding!";
                return View(new Aluno());
            }
            return View(aluno);
        }
    }
}