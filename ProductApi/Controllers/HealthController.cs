using Microsoft.AspNetCore.Mvc;

namespace ProductApi.Controllers;
[ApiController]
[Route("api/health")]
  public  class HealthController : ControllerBase
{
    [HttpGet]
      public  IActionResult Get()
    {
         return Ok("Đây là hàm get");
    }
    

}