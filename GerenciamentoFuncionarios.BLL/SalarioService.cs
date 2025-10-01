using GerenciamentoFuncionarios.DAL;
using GerenciamentoFuncionarios.Models;

namespace GerenciamentoFuncionarios.BLL
{
    public class SalarioService
    {
        private readonly Repository<Salario> _repo;

        public SalarioService(Repository<Salario> repo)
        {
            _repo = repo;
        }

        public IEnumerable<Salario> Listar() => _repo.GetAll();
        public Salario? Buscar(int id) => _repo.GetById(id);
        public void Criar(Salario s) => _repo.Add(s);
        public void Atualizar(Salario s) => _repo.Update(s);
        public void Excluir(Salario s) => _repo.Delete(s);
    }
}
