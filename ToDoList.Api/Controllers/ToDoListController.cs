using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Domain.Interfaces.Services;
using ToDoList.Domain.Models;

namespace ToDoList.Api.Controllers
{
    public class ToDoListController : MasterController
    {
        private readonly ITodoListService _services;

        public ToDoListController(ITodoListService service)
        {
            _services = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddItem([FromBody] ToDoListModel data)
        {
            var res = await _services.AddItem(data.Id, data.Title, data.Description, data.Category);
            return GetResponse(res);
        }

        [HttpPost("{idItem}")]
        public async Task<IActionResult> RegisterProgression([FromRoute] int idItem, [FromBody] ProgressionModel data)
        {
            var res = await _services.RegisterProgression(idItem, data.DateTime,data.Percent);
            return GetResponse(res);
        }


        [HttpPut("{idItem}")]
        public async Task<IActionResult> UpdateItem([FromRoute] int idItem, [FromBody] ToDoListModel data)
        {
            var res = await _services.UpdateItem(idItem, data.Description);
            return GetResponse(res);
        }

        [HttpDelete("{idItem}")]
        public async Task<IActionResult> RemoveItem([FromRoute] int idItem)
        {
            var res = await _services.RemoveItem(idItem);
            return GetResponse(res);
        }

        [HttpGet()]
        public async Task<IActionResult> PrintItems()
        {
            var res = await _services.PrintItems();
            return GetResponse(res);
        }

    }
}
