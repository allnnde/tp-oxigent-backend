using Microsoft.Extensions.DependencyInjection;
using ToDoList.Application;
using ToDoList.Domain.Interfaces.Services;
using ToDoList.Domain.Interfaces.Validators;
using ToDoList.Presentations;
using ToDoList.Repositories;
using ToDoList.Validators;

namespace ToDoList.Configuration
{
    public static class ServicesCollectorExtention
    {

        public static IServiceCollection RegisterToDoListDependecies(this IServiceCollection services)
        {
            services.AddTransient<ITodoListService, ToDoListService>();
            services.AddTransient<IToDoListValidator, ToDoListValidator>();
            services.AddSingleton<TodoListRepository>();
            services.AddSingleton<ToDoListInit>();           

            return services;
        }

    }
}
