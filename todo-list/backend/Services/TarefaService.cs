using TodoList.Models;

namespace TodoList.Services
{
    public class TarefaService
    {
        private static readonly List<Tarefa> tarefas = new();
        private static int contador = 1;

        public List<Tarefa> Listar() => tarefas;

        public Tarefa Adicionar(string nome)
        {
            var t = new Tarefa { Id = contador++, Nome = nome };
            tarefas.Add(t);
            return t;
        }

        public bool Concluir(int id)
        {
            var t = tarefas.FirstOrDefault(x => x.Id == id);
            if (t == null) return false;

            t.Concluida = true;
            return true;
        }

        public bool Excluir(int id)
        {
            var t = tarefas.FirstOrDefault(x => x.Id == id);
            if (t == null) return false;

            tarefas.Remove(t);
            return true;
        }
    }
}
