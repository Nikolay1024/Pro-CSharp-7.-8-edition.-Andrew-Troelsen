using AutoLotWebApi.DataAccessLayer.Models;
using AutoLotWebApi.DataAccessLayer.Repos;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace AutoLotWebApi.App.Controllers
{
    [RoutePrefix("api/Inventory")]
    public class InventoryController : ApiController
    {
        readonly InventoryRepo InventoryRepo = new InventoryRepo();

        public InventoryController()
        {
            // Настройка сопоставления с игнорированием свойств Orders, MakeColor.
            Mapper.Initialize(config => config.CreateMap<Inventory, Inventory>()
                .ForMember(i => i.Orders, options => options.Ignore())
                .ForMember(i => i.MakeColor, options => options.Ignore()));
        }

        //// GET api/Inventory
        //[HttpGet, Route("")]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/Inventory/5
        //[HttpGet, Route("{id}")]
        //public string Get(int id)
        //{
        //    return id.ToString();
        //}

        // GET api/Inventory
        [HttpGet, Route("")]
        public IEnumerable<Inventory> GetInventory()
        {
            List<Inventory> inventories = InventoryRepo.GetAll();
            List<Inventory> mappedInventories = Mapper.Map<List<Inventory>, List<Inventory>>(inventories);
            return mappedInventories;
        }

        // GET api/Inventory/5
        [HttpGet, Route("{id}", Name = "GetInventoryRoute")]
        [ResponseType(typeof(Inventory))]
        public IHttpActionResult GetInventory(int id)
        {
            Inventory inventory = InventoryRepo.GetOne(id);
            if (inventory == null)
                return NotFound();

            OkNegotiatedContentResult<Inventory> inventoryWithStatusCode200 = Ok(Mapper.Map<Inventory, Inventory>(inventory));
            return inventoryWithStatusCode200;
        }

        // PUT api/Inventory/5
        [HttpPut, Route("{id}")]
        [ResponseType(typeof(void))]
        public IHttpActionResult PutInventory(int id, Inventory inventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != inventory.Id)
                return BadRequest();

            try
            {
                InventoryRepo.Save(inventory);
            }
            catch (Exception ex)
            {
                // В производственном приложении здесь должны быть дополнительные действия.
                throw;
            }

            StatusCodeResult voidResultWithStatusCode204 = StatusCode(HttpStatusCode.NoContent);
            return voidResultWithStatusCode204;
        }

        // POST api/Inventory
        [HttpPost, Route("")]
        [ResponseType(typeof(Inventory))]
        public IHttpActionResult PostInventory(Inventory inventory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                InventoryRepo.Add(inventory);
            }
            catch (Exception ex)
            {
                // В производственном приложении здесь должны быть дополнительные действия.
                throw;
            }

            CreatedAtRouteNegotiatedContentResult<Inventory> createdInventoryWithStatusCode201 =
                CreatedAtRoute("GetInventoryRoute", new { id = inventory.Id }, inventory);
            return createdInventoryWithStatusCode201;
        }

        // DELETE api/Inventory/10
        [HttpDelete, Route("{id}")]
        [ResponseType(typeof(void))]
        public IHttpActionResult DeleteInventory(int id, Inventory inventory)
        {
            if (id != inventory.Id)
                return BadRequest();

            try
            {
                InventoryRepo.Delete(inventory);
            }
            catch (Exception ex)
            {
                // В производственном приложении здесь должны быть дополнительные действия.
                throw;
            }

            OkResult voidResultWithStatusCode200 = Ok();
            return voidResultWithStatusCode200;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                InventoryRepo.Dispose();

            base.Dispose(disposing);
        }
    }
}