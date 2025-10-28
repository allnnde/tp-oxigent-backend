using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.Interfaces.Services;
using ToDoList.Domain.Interfaces.Validators;
using ToDoList.Domain.Models;
using ToDoList.Repositories;

namespace ToDoList.Application
{
    public class ToDoListService : ITodoListService
    {
        private readonly TodoListRepository _repository;
        private readonly IToDoListValidator _validator;

        public ToDoListService(TodoListRepository repository, IToDoListValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<ResponseModel<ToDoListModel>> AddItem(int id, string title, string description, string category)
        {
            var res = new ResponseModel<ToDoListModel>();
            var item = new ToDoListModel();
            item.Id = id;
            item.Title = title;
            item.Description = description;
            item.Category = category;

            var validation = await _validator.ValidateItem(item);

            if (!validation.IsValid)
            {
                res.AddError(validation.Error);
                return res;
            }

            var saved = await _repository.Add(item);

            res.Object = item;
            return res;
        }

        public async Task<ResponseModel<IEnumerable<ToDoListModel>>> PrintItems()
        {
            var data = await _repository.GetAll();
            var res = new ResponseModel<IEnumerable<ToDoListModel>>();
            res.Object = data;
            return res;
        }

        public async Task<ResponseModel<bool>> RegisterProgression(int idItem, DateTime dateTime, decimal percent)
        {
            var res = new ResponseModel<bool>();
            var item = await _repository.GetById(idItem);

            if (item == null)
            {
                res.AddError($"Item {idItem} not found");
                return res;
            }

            var progression = new ProgressionModel();
            progression.Percent = percent;
            progression.DateTime = dateTime;

            var validation = await _validator.ValidateProgression(item, progression);

            if (!validation.IsValid)
            {
                res.AddError(validation.Error);
                return res;
            }
            item.Progressions.Add(progression);
            await _repository.Update(idItem, item);
            res.Object = true;
            return res;
        }

        public async Task<ResponseModel<bool>> RemoveItem(int id)
        {
            var res = new ResponseModel<bool>();
            var item = await _repository.GetById(id);

            if (item == null)
            {
                res.AddError($"Item {id} not found");
                return res;
            }

            var validation = await _validator.ValidateDeletation(item);

            if (!validation.IsValid)
            {
                res.AddError(validation.Error);
                return res;
            }

            await _repository.Delete(id);
            res.Object = true;
            return res;

        }

        public async Task<ResponseModel<ToDoListModel>> UpdateItem(int id, string description)
        {
            var res = new ResponseModel<ToDoListModel>();
            var item = await _repository.GetById(id);

            if (item == null)
            {
                res.AddError($"Item {id} not found");
                return res;
            }

            var validation = await _validator.ValidateItem(item);

            if (!validation.IsValid)
            {
                res.AddError(validation.Error);
                return res;
            }

            item.Description = description;
            await _repository.Update(id, item);
            res.Object = item;
            return res;
        }
    }
}
