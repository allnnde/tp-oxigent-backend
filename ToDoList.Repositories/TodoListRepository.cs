using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.Models;

namespace ToDoList.Repositories
{
    public class TodoListRepository : ITodoListRepository, IBaseRepository<ToDoListModel>
    {
        private static IList<ToDoListModel> _toDoListDB = new List<ToDoListModel>();
        private static IList<string> _categories = new List<string>() { "CAT_1", "CAT_2", "CAT_3" };

        public TodoListRepository()
        {
            if (_toDoListDB.Any())
                _toDoListDB.Clear();
        }


        public Task<bool> Add(ToDoListModel data)
        {
            _toDoListDB.Add(data);
            return Task.FromResult(true);
        }

        public Task<bool> Delete(int id)
        {
            var data = _toDoListDB.FirstOrDefault(p => p.Id == id);
            if (data == null)
                return Task.FromResult(false);

            _toDoListDB.Remove(data);
            return Task.FromResult(true);
        }

        public Task<IEnumerable<ToDoListModel>> GetAll()
        {
            return Task.FromResult(_toDoListDB.AsEnumerable());
        }

        public List<string> GetAllCategories()
        {
            return _categories.ToList();
        }

        public Task<ToDoListModel> GetById(int id)
        {
            var data = _toDoListDB.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(data);
        }

        public int GetNextId()
        {
            return _toDoListDB.Count() + 1;
        }

        public Task<bool> Update(int id, ToDoListModel data)
        {
            var oldData = _toDoListDB.FirstOrDefault(p => p.Id == id);
            oldData = data;
            return Task.FromResult(true);
        }
    }
}
