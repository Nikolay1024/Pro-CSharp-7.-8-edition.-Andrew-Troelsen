using AutoLotCoreApi.DataAccessLayer.Repos;
using AutoLotCoreApi.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace AutoLotCoreApi.Api.Controllers
{
    [Produces("application/json")]
    [Route("api/Inventory")]
    public class InventoryController : Controller
    {
        readonly IInventoryRepo InventoryRepo;

        // Внедрение зависимости IInventoryRepo.
        public InventoryController(IInventoryRepo inventoryRepo)
        {
            InventoryRepo = inventoryRepo;
            // Настройка сопоставления с игнорированием свойств Orders.
            Mapper.Initialize(config => config.CreateMap<Inventory, Inventory>()
                .ForMember(i => i.Orders, options => options.Ignore()));
        }

        // GET: api/Inventory
        [HttpGet]
        public IEnumerable<Inventory> GetInventory()
        {
            List<Inventory> inventories = InventoryRepo.GetAll();
            List<Inventory> mappedInventories = Mapper.Map<List<Inventory>, List<Inventory>>(inventories);
            return mappedInventories;
        }

        // GET: api/Inventory/5
        [HttpGet("{id}", Name = "GetInventoryRoute")]
        // Атрибут [FromRoute] гарантирует, что id поступает из маршрута.
        public IActionResult GetInventory([FromRoute] int id)
        {
            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return NotFound();

            OkObjectResult inventoryWithStatusCode200 = Ok(Mapper.Map<Inventory, Inventory>(inventory));
            return inventoryWithStatusCode200;
        }

        // PUT: api/Inventory/5
        [HttpPut("{id}")]
        // Атрибут [FromBody] гарантирует, что Inventory поступает из тела запроса.
        public IActionResult PutInventory([FromRoute] int id, [FromBody] Inventory inventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != inventory.Id)
                return BadRequest();

            // Код обработки ошибок был удален, т.к. AutoLotExceptionFilter будет перехватывать все исключения
            // и обрабатывать их, возвращая подходящие данные JSON на основе среды.
            InventoryRepo.Update(inventory);

            NoContentResult voidResultWithStatusCode204 = NoContent();
            return voidResultWithStatusCode204;
        }

        // POST: api/Inventory
        [HttpPost]
        public IActionResult PostInventory([FromBody] Inventory inventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Код обработки ошибок был удален, т.к. AutoLotExceptionFilter будет перехватывать все исключения
            // и обрабатывать их, возвращая подходящие данные JSON на основе среды.
            InventoryRepo.Add(inventory);

            //CreatedAtActionResult createdInventoryWithStatusCode201 = CreatedAtAction("GetInventory", new { id = inventory.Id }, inventory);
            //return createdInventoryWithStatusCode201;
            CreatedAtRouteResult createdInventoryWithStatusCode201 = CreatedAtRoute("GetInventoryRoute", new { id = inventory.Id }, inventory);
            return createdInventoryWithStatusCode201;
        }

        // DELETE: api/Inventory/5
        [HttpDelete("{id}/{timestamp}")]
        public IActionResult DeleteInventory([FromRoute] int id, [FromRoute] string timestamp)
        {
            if (!timestamp.StartsWith("\""))
                timestamp = $"\"{timestamp}\"";

            byte[] timestampByteArr = JsonConvert.DeserializeObject<byte[]>(timestamp);

            // Код обработки ошибок был удален, т.к. AutoLotExceptionFilter будет перехватывать все исключения
            // и обрабатывать их, возвращая подходящие данные JSON на основе среды.
            InventoryRepo.Delete(id, timestampByteArr);

            OkResult voidResultWithStatusCode200 = Ok();
            return voidResultWithStatusCode200;
        }
    }
}
