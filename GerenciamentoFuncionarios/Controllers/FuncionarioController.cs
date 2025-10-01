using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoFuncionarios.Controllers
{
    public class FuncionarioController : Controller
    {
        private readonly FuncionarioService _service;

        public FuncionarioController(FuncionarioService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var funcionarios = _service.Listar();
            return View(funcionarios);

        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Funcionario funcionario)
        {
            _service.Criar(funcionario);
            return RedirectToAction("Index");
        }
    }
}
