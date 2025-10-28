using ToDoList.Domain.Models;

namespace ToDoList.Domain.Interfaces.Repositories
{
    public interface ITodoListRepository
    {
        int GetNextId();
        List<string> GetAllCategories();
    }
}
