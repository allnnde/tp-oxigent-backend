using ToDoList.Domain.Models;

namespace ToDoList.Domain.Interfaces.Services
{
    public interface ITodoListService
    {
        Task<ResponseModel<ToDoListModel>> AddItem(int id, string title, string description, string category);
        Task<ResponseModel<ToDoListModel>> UpdateItem(int id, string description);
        Task<ResponseModel<bool>> RemoveItem(int id);
        Task<ResponseModel<bool>> RegisterProgression(int idItem, DateTime dateTime, decimal percent);
        Task<ResponseModel<IEnumerable<ToDoListModel>>> PrintItems();
    }

}
