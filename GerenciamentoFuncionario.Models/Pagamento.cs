using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios.Models
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int FuncionarioID { get; set; }
        public decimal Valor {  get; set; }
        public DateTime DataPagamento { get; set; }
    }
}
