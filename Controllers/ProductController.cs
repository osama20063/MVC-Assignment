using Microsoft.AspNetCore.Mvc;
using MVC_1.Models;

namespace MVC_1.Controllers
{
    [Route("Prod")]

    public class ProductController : Controller

    {
        #region Routing
        [HttpGet("Json")]
        public IActionResult JsonAction()
        {
            return Json("Hello From Json Action");
        }


        #endregion



        #region Model Binding
        public IActionResult Search(ProductFilter filter)

        {
            return View();
        }



        public IActionResult GetById([FromQuery] int id , [FromQuery(Name = "id2")] int otherId)
        {
            return Json("");
        }
        #endregion
    }
}
