using GerenciamentoFuncionarios.BLL;
using GerenciamentoFuncionarios.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GerenciamentoFuncionarios.Controllers
{
    public class HomeController : Controller
    {
        private readonly FuncionarioService _funcionarioService;
        private readonly CargoService _cargoService;
        private readonly PagamentoService _pagamentoService;

        public HomeController(
            FuncionarioService funcionarioService,
            CargoService cargoService,
            PagamentoService pagamentoService)
        {
            _funcionarioService = funcionarioService;
            _cargoService = cargoService;
            _pagamentoService = pagamentoService;
        }

        public IActionResult Index()
        {
            var funcionarios = _funcionarioService.Listar();
            var cargos = _cargoService.Listar();
            var pagamentos = _pagamentoService.Listar();

            var viewModel = new DashboardViewModel
            {
                TotalFuncionarios = funcionarios.Count(),
                TotalCargos = cargos.Count(),
                TotalPagamentos = pagamentos.Count(),
                TotalValorPago = pagamentos.Sum(p => p.Valor)
            };

            return View(viewModel);
        }
    }
}
