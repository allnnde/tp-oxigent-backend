
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using ToDoList.Configuration;
using ToDoList.Presentations;
using ToDoList.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ToDoList
{
    internal class Program
    {

        private static Dictionary<string, Action> menu = new Dictionary<string, Action>();
        private static ToDoListInit app;
        private static TodoListRepository repository;

        static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                    .Build();

            // Set up DI container
            ServiceCollection services = new();

            // Add IConfiguration to DI
            services.AddSingleton<IConfiguration>(configuration);

            services.RegisterToDoListDependecies();

            // Build the provider
            var provider = services.BuildServiceProvider();

            app = provider.GetRequiredService<ToDoListInit>();
            repository = provider.GetRequiredService<TodoListRepository>();

            menu.Add("1. Crear Tarea.", CreateItem);
            menu.Add("2. Agregar Progreso.", CreateProggretion);
            menu.Add("3. Modificar Tarea.", ModifyItem);
            menu.Add("4. Eliminar Tarea.", DeleteItem);
            menu.Add("5. Mostrar Tareas.", ShowItems);
            menu.Add("6. Limpiar pantalla.", Console.Clear);
            menu.Add("7. Salir.", () => Environment.Exit(0));

            while (true)
            {
                Console.WriteLine("Seleccione una opcion.");

                foreach (var item in menu)
                {
                    Console.WriteLine(item.Key);
                }
                if (!int.TryParse(Console.ReadLine(), out var option) || option >= menu.Count || option < 0)
                {
                    Console.WriteLine("Opcion invalida. vuelta a elejir");
                    break;
                }
                --option;
                menu.ElementAt(option).Value();
            }
        }

        private static void ShowItems()
        {
            app.PrintItems();

            EndSelectedAction();
        }

        private static void DeleteItem()
        {
            Console.WriteLine("Ingrese el id que desea eliminar.");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Id invalido.");
                return;
            }

            app.RemoveItem(id);

            EndSelectedAction();
        }

        private static void ModifyItem()
        {
            Console.WriteLine("Ingrese el id que desea modificar.");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Id invalido.");
                return;
            }

            Console.WriteLine("Inserte la nueva description.");

            var description = Console.ReadLine();

            app.UpdateItem(id, description);

            EndSelectedAction();
        }

        private static void CreateProggretion()
        {
            Console.WriteLine("Ingrese el id de la tarea del nuevo progreso.");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Id invalido.");
                return;
            }

            Console.WriteLine("Ingrese el procentaje cumplido.");

            if (!decimal.TryParse(Console.ReadLine(), out var percent))
            {
                Console.WriteLine("Porsentaje invalido.");
                return;
            }

            Console.WriteLine("Ingrese La fecha del progreso (dd/MM/yyyy HH:mm).");

            if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                Console.WriteLine("Fecha en formato incorrecto.");
                return;
            }

            app.RegisterProgression(id, date, percent);
            EndSelectedAction();
        }

        private static void CreateItem()
        {
            Console.WriteLine("Inserte el titulo.");

            var title = Console.ReadLine();

            Console.WriteLine("Inserte la description.");

            var description = Console.ReadLine();

            Console.WriteLine($"Inserte la nueva description. ({string.Join(",", repository.GetAllCategories())})");

            var category = Console.ReadLine();

            app.AddItem(repository.GetNextId(), title, description, category);

            EndSelectedAction();
        }

        private static void EndSelectedAction()
        {
            Console.WriteLine("Enter para continuar");
            Console.ReadLine();
        }
    }
}
