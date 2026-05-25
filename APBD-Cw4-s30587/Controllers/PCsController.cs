using APBD_Cw4_s30587.DTOs;
using APBD_Cw4_s30587.Exceptions;
using APBD_Cw4_s30587.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Cw4_s30587.Controllers;

[ApiController]
[Route("/api/pcs")]
public class PCsController(IPCService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetByIdAsync(id, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ModifyPcDTO pc, CancellationToken cancellationToken)
    {
        try
        {
            return Created("", await service.CreateAsync(pc, cancellationToken));
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ModifyPcDTO pc,
        CancellationToken cancellationToken)
    {
        try
        {
            await service.UpdateAsync(id, pc, new CancellationToken());
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return BadRequest();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return BadRequest();
        }
    }
}