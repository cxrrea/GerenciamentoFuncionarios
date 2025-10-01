using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios.Models
{
    public class Salario
    {
        public int Id { get; set; }
        public int CargoId { get; set; }
        public decimal Valor { get; set; }

    }
}
