using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoFuncionarios.Controllers
{
    public class JornadaTrabalhoController : Controller
    {
        private readonly JornadaTrabalhoService _service;
        public JornadaTrabalhoController(JornadaTrabalhoService service) { _service = service; }

        public IActionResult Index() => View(_service.Listar());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(JornadaTrabalho jornada)
        {
            _service.Criar(jornada);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var f = _service.Buscar(id);
            return View(f);
        }

        [HttpPost]
        public IActionResult Edit(JornadaTrabalho jornada)
        {
            _service.Atualizar(jornada);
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
