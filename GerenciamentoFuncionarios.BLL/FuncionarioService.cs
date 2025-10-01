using GerenciamentoFuncionarios.Models;
using GerenciamentoFuncionarios.DAL;

namespace GerenciamentoFuncionarios.BLL
{
    public class FuncionarioService
    {
        private readonly Repository<Funcionario> _repo;

        public FuncionarioService(Repository<Funcionario> repo)
        {
            _repo = repo;
        }

        public IEnumerable<Funcionario> Listar() => _repo.GetAll();
        public Funcionario? Buscar(int id) => _repo.GetById(id);
        public void Criar(Funcionario funcionario) => _repo.Add(funcionario);
        public void Atualizar(Funcionario funcionario) => _repo.Update(funcionario);
        public void Excluir(Funcionario funcionario) => _repo.Delete(funcionario);
    }
}
