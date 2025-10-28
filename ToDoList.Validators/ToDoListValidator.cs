using System.Timers;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.Interfaces.Validators;
using ToDoList.Domain.Models;
using ToDoList.Repositories;

namespace ToDoList.Validators
{
    public class ToDoListValidator : IToDoListValidator
    {
        private readonly TodoListRepository _repository;

        public ToDoListValidator(TodoListRepository repository)
        {
            _repository = repository;
        }
        public Task<ValidateResultModel> ValidateDeletation(ToDoListModel item)
        {
            var validateResultModel = new ValidateResultModel();
            var currentProgresTotal = item.Progressions.Sum(p => p.Percent);
            if (currentProgresTotal >= 50)
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = $"No se puede eliminar una tarea con un progreso mayor al 50% (% actual= {currentProgresTotal}%)";
                return Task.FromResult(validateResultModel);
            }
            return Task.FromResult(validateResultModel);

        }

        public Task<ValidateResultModel> ValidateItem(ToDoListModel item)
        {
            var validateResultModel = new ValidateResultModel();
            var categories = _repository.GetAllCategories();
            if (string.IsNullOrEmpty(item.Title))
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = "El titulo es requerido";
                return Task.FromResult(validateResultModel);
            }

            if (string.IsNullOrEmpty(item.Description))
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = "La descripcion es requerido";
                return Task.FromResult(validateResultModel);
            }

            if (string.IsNullOrEmpty(item.Category))
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = "La categoria es requerido";
                return Task.FromResult(validateResultModel);
            }
            else if (!categories.Contains(item.Category))
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = $"La categoria no esta dentro de las opciones posibles ({string.Join(";", categories)})";
                return Task.FromResult(validateResultModel);
            }
            return Task.FromResult(validateResultModel);
        }

        public Task<ValidateResultModel> ValidateProgression(ToDoListModel item, ProgressionModel progression)
        {
            var validateResultModel = new ValidateResultModel();
            var actualPercent = item.Progressions.Sum(p => p.Percent);
            var finalPerfect = actualPercent + progression.Percent;
            var maxDate = (DateTime?) (item.Progressions.Any() ? item.Progressions.Max(p => p.DateTime) : null);

            if (maxDate.HasValue && maxDate >= progression.DateTime)
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = $"La fecha del progreso debe ser mayor al ultimo progreso ({maxDate:dd/MM/yyyy HH:mm}).";
                return Task.FromResult(validateResultModel);
            }

            if (progression.Percent > 100)
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = "el progreso sobrepasa el 100% del cumplimiento.";
                return Task.FromResult(validateResultModel);

            }
            if (progression.Percent <= 0)
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = "El progreso a ingresar debe ser mayor a cero.";
                return Task.FromResult(validateResultModel);

            }
            if (finalPerfect > 100)
            {
                validateResultModel.IsValid = false;
                validateResultModel.Error = "Agregar este progreso sobrepasaria el 100% del cumplimiento";
                return Task.FromResult(validateResultModel);

            }
            return Task.FromResult(validateResultModel);
        }
    }
}
