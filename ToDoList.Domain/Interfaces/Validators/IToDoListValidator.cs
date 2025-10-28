using ToDoList.Domain.Models;

namespace ToDoList.Domain.Interfaces.Validators
{
    public interface IToDoListValidator
    {
        Task<ValidateResultModel> ValidateDeletation(ToDoListModel item);
        Task<ValidateResultModel> ValidateItem(ToDoListModel item);
        Task<ValidateResultModel> ValidateProgression(ToDoListModel item, ProgressionModel progression);
    }
}
