

using System;
using ToDoList.Domain.Interfaces.Presentation;
using ToDoList.Domain.Interfaces.Services;

namespace ToDoList.Presentations
{
    public class ToDoListInit : ITodoList
    {
        private readonly ITodoListService _todoListService;

        public ToDoListInit(ITodoListService todoListService)
        {
            _todoListService = todoListService;
        }

        public void AddItem(int id, string title, string description, string category)
        {
            var res = _todoListService.AddItem(id, title, description, category).Result;
            if (res.Ok)
            {
                Console.WriteLine($"se creo el todo ${res.Object.Title} con id  {res.Object.Id}");
            }
            else
            {
                Console.WriteLine("Hubo algun problema en el guardado:");
                Console.WriteLine(res.Errors);
            }
        }

        public void PrintItems()
        {
            var res = _todoListService.PrintItems().Result;
            if (!res.Object.Any())
                Console.WriteLine("Lista vacia.");
            foreach (var item in res.Object)
            {
                Console.WriteLine(item);
            }

        }

        public void RegisterProgression(int id, DateTime dateTime, decimal percent)
        {
            var res = _todoListService.RegisterProgression(id, dateTime, percent).Result;
            if (res.Ok)
            {
                Console.WriteLine($"se creo el progreso");
            }
            else
            {
                Console.WriteLine("Hubo algun problema en el guardado:");
                Console.WriteLine(res.Errors);
            }
        }

        public void RemoveItem(int id)
        {
            var res = _todoListService.RemoveItem(id).Result;
            if (res.Ok)
            {
                Console.WriteLine($"se elimino la tarea.");
            }
            else
            {
                Console.WriteLine("Hubo algun problema en el guardado:");
                Console.WriteLine(res.Errors);
            }
        }

        public void UpdateItem(int id, string description)
        {
            var res = _todoListService.UpdateItem(id, description).Result;
            if (res.Ok)
            {
                Console.WriteLine($"se actualizo la tarea.");
            }
            else
            {
                Console.WriteLine("Hubo algun problema en el guardado:");
                Console.WriteLine(res.Errors);
            }
        }
    }
}
