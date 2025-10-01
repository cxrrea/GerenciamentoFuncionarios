using GerenciamentoFuncionarios.DAL;
using GerenciamentoFuncionarios.Models;

namespace GerenciamentoFuncionarios.BLL
{
    public class JornadaTrabalhoService
    {
        private readonly Repository<JornadaTrabalho> _repo;

        public JornadaTrabalhoService(Repository<JornadaTrabalho> repo)
        {
            _repo = repo;
        }

        public IEnumerable<JornadaTrabalho> Listar() => _repo.GetAll();
        public JornadaTrabalho? Buscar(int id) => _repo.GetById(id);
        public void Criar(JornadaTrabalho j) => _repo.Add(j);
        public void Atualizar(JornadaTrabalho j) => _repo.Update(j);
        public void Excluir(JornadaTrabalho j) => _repo.Delete(j);
    }
}
