using System.ComponentModel.DataAnnotations;
using ToDoList.Application;
using ToDoList.Repositories;
using ToDoList.Validators;

namespace ToDoList.Tests
{
    [TestClass]
    public sealed class ToDoListServiceTest
    {
        private TodoListRepository repository;
        private ToDoListValidator validator;
        private ToDoListService services;

        [TestInitialize]
        public void Init()
        {

            repository = new TodoListRepository();
            validator = new ToDoListValidator(repository);
            services = new ToDoListService(repository, validator);

        }


        [TestMethod]
        public async Task Happy_PastAsync()
        {
            var id = 1;
            var title = "test_title";
            var desciption = "test_desciption";
            var category = "CAT_1";
            var res = await services.AddItem(id, title, desciption, category);
            var data = res.Object;
            Assert.IsNotNull(res);
            Assert.IsNotNull(data);
            Assert.IsTrue(res.Ok);
            Assert.AreEqual(data.Id, id);
            Assert.AreEqual(data.Title, title);
            Assert.AreEqual(data.Description, desciption);
            Assert.AreEqual(data.Category, category);


            var procent = 50;
            var date = new DateTime(2025, 01, 01, 10, 0, 0);
            var resP = await services.RegisterProgression(id, date, procent);
            Assert.IsNotNull(resP);
            Assert.IsTrue(resP.Ok);
            var dataP = await repository.GetById(id);
            Assert.AreEqual(dataP.Progressions.Count, 1);

        }

        [TestMethod]
        public async Task ADD_Must_Requerid_TitleAsync()
        {
            var id = 2;
            var title = "";
            var desciption = "test_desciption";
            var category = "CAT_1";
            var res = await services.AddItem(id, title, desciption, category);

            Assert.IsNotNull(res);
            Assert.IsFalse(res.Ok);
            Assert.AreEqual(res.Errors, "El titulo es requerido");

        }

        [TestMethod]
        public async Task ADD_PROGRESSION_Most_Validate_Upper_100Async()
        {
            var id = 3;
            var title = "test_title";
            var desciption = "test_desciption";
            var category = "CAT_1";
            var res = await services.AddItem(id, title, desciption, category);
            var data = res.Object;
            Assert.IsNotNull(res);
            Assert.IsNotNull(data);
            Assert.IsTrue(res.Ok);
            Assert.AreEqual(data.Id, id);
            Assert.AreEqual(data.Title, title);
            Assert.AreEqual(data.Description, desciption);
            Assert.AreEqual(data.Category, category);


            var procent = 101;
            var date = new DateTime(2025, 01, 01, 10, 0, 0);
            var resP = await services.RegisterProgression(id, date, procent);
            Assert.IsNotNull(resP);
            Assert.IsFalse(resP.Ok);
            Assert.AreEqual(resP.Errors, "el progreso sobrepasa el 100% del cumplimiento.");
            var dataP = await repository.GetById(id);
            Assert.AreEqual(dataP.Progressions.Count, 0);

        }

        [TestMethod]
        public async Task ADD_PROGRESSION_Most_Validate_Two_Proggretion_PercentAsync()
        {
            var id = 4;
            var title = "test_title";
            var desciption = "test_desciption";
            var category = "CAT_1";
            var res = await services.AddItem(id, title, desciption, category);
            var data = res.Object;
            Assert.IsNotNull(res);
            Assert.IsNotNull(data);
            Assert.IsTrue(res.Ok);
            Assert.AreEqual(data.Id, id);
            Assert.AreEqual(data.Title, title);
            Assert.AreEqual(data.Description, desciption);
            Assert.AreEqual(data.Category, category);


            var procent = 50;
            var date = new DateTime(2025, 01, 01, 10, 0, 0);
            var resP = await services.RegisterProgression(id, date, procent);

            var procent2 = 51;
            var date2 = new DateTime(2025, 01, 01, 10, 10, 0);
            var resP2 = await services.RegisterProgression(id, date2 , procent2);
            Assert.IsFalse(resP2.Ok);
            Assert.AreEqual(resP2.Errors, "Agregar este progreso sobrepasaria el 100% del cumplimiento");


            
        }
        [TestMethod]
        public async Task DELETE_Most_Validate_Validate_Upper_50Async()
        {
            var id = 5;
            var title = "test_title";
            var desciption = "test_desciption";
            var category = "CAT_1";
            var res = await services.AddItem(id, title, desciption, category);
            var data = res.Object;
            Assert.IsNotNull(res);
            Assert.IsNotNull(data);
            Assert.IsTrue(res.Ok);
            Assert.AreEqual(data.Id, id);
            Assert.AreEqual(data.Title, title);
            Assert.AreEqual(data.Description, desciption);
            Assert.AreEqual(data.Category, category);


            var procent = 60;
            var date = new DateTime(2025, 01, 01, 10, 0, 0);
            var resP = await services.RegisterProgression(id, date, procent);


            var resD = await services.RemoveItem(id);
            Assert.IsFalse(resD.Ok);
            Assert.AreEqual(resD.Errors, $"No se puede eliminar una tarea con un progreso mayor al 50% (% actual= {procent}%)");


        }
    }
}
