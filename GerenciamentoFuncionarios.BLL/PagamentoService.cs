using GerenciamentoFuncionarios.DAL;
using GerenciamentoFuncionarios.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios.BLL
{
    public class PagamentoService
    {
        private readonly Repository<Pagamento> _repo;

        public PagamentoService(Repository<Pagamento> repo)
        {
            _repo = repo;
        }

        public IEnumerable<Pagamento> Listar() => _repo.GetAll();
        public Pagamento? Buscar(int id) => _repo.GetById(id);
        public void Criar(Pagamento pagamento) => _repo.Add(pagamento);
        public void Atualizar(Pagamento pagamento) => _repo.Update(pagamento);
        public void Excluir(Pagamento pagamento) => _repo.Delete(pagamento);
    }
}
