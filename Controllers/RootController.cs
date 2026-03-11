using Microsoft.AspNetCore.Mvc;

namespace FinancialApi.Controllers
{
    [Route("/")]
    [ApiController]
    public class RootController : ControllerBase
    {
        [HttpGet]
        public ActionResult Get()
        {
            return Ok(new { api = "FinancialApi", status = "up" });
        }
    }
}
