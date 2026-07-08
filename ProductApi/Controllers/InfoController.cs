using Microsoft.AspNetCore.Mvc;

namespace ProductApi.Controllers;
[ApiController]
[Route("api/info")]
  public  class InfoController  : ControllerBase
{
    [HttpGet]
      public  IActionResult Get()
    {
        return Ok(new
        {
            Project = "Product API",
            Description = "Web API học ASP.NET Core",
            Version = "v1",
            Environment = "Development",
            CreatedDate = DateTime.Now.ToString("dd/MM/yyyy"),
            Status = "Running"
        });
    }
   
}