using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoFuncionarios.Controllers
{
    public class CargoController : Controller
    {
        private readonly CargoService _service;
        public CargoController(CargoService service) { _service = service; }

        public IActionResult Index() => View(_service.Listar());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Cargo cargo)
        {
            _service.Criar(cargo);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var f = _service.Buscar(id);
            return View(f);
        }

        [HttpPost]
        public IActionResult Edit(Cargo cargo)
        {
            _service.Atualizar(cargo);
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
