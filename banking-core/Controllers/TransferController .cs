using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/transfers")]
public class TransferController : ControllerBase
{
    private readonly IMediator mediator;

    public TransferController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost]

    public async Task<IActionResult> Transfer(
    TransferCommand cmd)
    {

        var id = await mediator.Send(cmd);

        return Ok(id);

    }
}