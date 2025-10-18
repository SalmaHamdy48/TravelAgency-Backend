using Application.Features.HotelListing.Dtos;
using Application.Features.HotelListing.Queries.GetAll;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Web.Api.Controllers;

[Route("api/[controller]")]
public class HotelsController : ApiBaseController
{

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] HotelsFilter filter)
    {
        var query = new GetAllHotelsQuery(filter);
        var result = await mediator.Send(query);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }
}