using Application.Features.Bus.Commands.Create;
using Application.Features.Bus.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BusController : ControllerBase
{
    private readonly IMediator _mediator;
    public BusController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("/createBus")]
    public async Task<IActionResult> Create([FromForm] CreateBusCommand createBusCommand)
    {
        CreateBusResponse response = await _mediator.Send(createBusCommand);
        return Ok(response);
    }

    [HttpGet("getAllBus")]
    public async Task<IActionResult> GetAllBus([FromQuery] GetAllBusQuery getAllBusQuery)
    {
        List<GetAllBusQueryReponse> reponses = await _mediator.Send(getAllBusQuery);
        return Ok(reponses);
    }
}
