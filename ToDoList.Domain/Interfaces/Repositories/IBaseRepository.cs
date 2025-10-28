namespace ToDoList.Domain.Interfaces.Repositories
{
    public interface IBaseRepository<T>
    {
        Task<bool> Add(T data);
        Task<IEnumerable<T>> GetAll();
        Task<T> GetById(int id);
        Task<bool> Update(int id, T data);
        Task<bool> Delete(int id);
    }
}
