using Microsoft.AspNetCore.Mvc;

namespace Web.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WorkoutController : ControllerBase
{
    [HttpGet(Name = "GetWorkout")]
    public string Get()
    {
        return "This is your workout plan!";
    }
}