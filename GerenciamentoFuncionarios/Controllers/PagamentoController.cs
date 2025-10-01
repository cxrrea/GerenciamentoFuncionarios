using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoFuncionarios.Controllers
{
    public class PagamentoController : Controller
    {
        private readonly PagamentoService _service;
        public PagamentoController(PagamentoService service) { _service = service; }

        public IActionResult Index() => View(_service.Listar());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Pagamento pagamento)
        {
            _service.Criar(pagamento);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var f = _service.Buscar(id);
            return View(f);
        }

        [HttpPost]
        public IActionResult Edit(Pagamento pagamento)
        {
            _service.Atualizar(pagamento);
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
