using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw7_s32557.DTOs;
using PJATK_APBD_Cw7_s32557.Services;

namespace PJATK_APBD_Cw7_s32557.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PcResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PcResponseDto>>> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    [ProducesResponseType(typeof(PcWithComponentsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcWithComponentsResponseDto>> GetByIdWithComponents(int id)
    {
        var pc = await _pcService.GetByIdWithComponentsAsync(id);

        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PcResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PcResponseDto>> Create(CreatePcRequestDto request)
    {
        var createdPc = await _pcService.CreateAsync(request);

        return StatusCode(StatusCodes.Status201Created, createdPc);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PcResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcResponseDto>> Update(int id, UpdatePcRequestDto request)
    {
        var updatedPc = await _pcService.UpdateAsync(id, request);

        if (updatedPc is null)
        {
            return NotFound();
        }

        return Ok(updatedPc);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}