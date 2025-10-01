using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios.Models
{
    public class JornadaTrabalho
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = "";
        public int HorasSemanais { get; set; }
    }
}
