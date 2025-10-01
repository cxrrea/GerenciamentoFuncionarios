using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoFuncionarios.Controllers
{
    public class    SalarioController : Controller
    {
        private readonly SalarioService _service;
        public SalarioController(SalarioService service) { _service = service; }

        public IActionResult Index() => View(_service.Listar());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Salario salario)
        {
            _service.Criar(salario);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var f = _service.Buscar(id);
            return View(f);
        }

        [HttpPost]
        public IActionResult Edit(Salario salario)
        {
            _service.Atualizar(salario);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var f = _service.Buscar(id);
            if (f != null) _service.Excluir(f);
            return RedirectToAction("Index");
        }
    }
}
