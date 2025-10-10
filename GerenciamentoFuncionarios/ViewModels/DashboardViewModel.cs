namespace GerenciamentoFuncionarios.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalFuncionarios { get; set; }
        public int TotalCargos { get; set; }
        public int TotalPagamentos { get; set; }
        public decimal TotalValorPago { get; set; } // soma dos pagamentos, se quiser exibir
    }
}
