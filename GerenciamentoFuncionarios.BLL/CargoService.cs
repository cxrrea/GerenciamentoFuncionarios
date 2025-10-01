using GerenciamentoFuncionarios.DAL;
using GerenciamentoFuncionarios.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFuncionarios.BLL
{
    public class CargoService
    {
        private readonly Repository<Cargo> _repo;

        public CargoService(Repository<Cargo> repo)
        {
            _repo = repo;
        }

        public IEnumerable<Cargo> Listar() => _repo.GetAll();
        public Cargo? Buscar(int id) => _repo.GetById(id);

        public void Criar(Cargo cargo) => _repo.Add(cargo);

        public void Atualizar(Cargo cargo) => _repo.Update(cargo);

        public void Excluir(Cargo cargo) => _repo.Delete(cargo);

    }
}
