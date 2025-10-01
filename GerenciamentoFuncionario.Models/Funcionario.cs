namespace GerenciamentoFuncionarios.Models
{
    public class Funcionario
    {
        public int id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public int CargoId { get; set; }
        public int JornadaTrabalhoId { get; set; }


    }
}
