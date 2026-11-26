using Microsoft.AspNetCore.Mvc;
using Products.Business.Dtos;
using Products.Business.Services;

namespace Products.Api.Controllers;

/// <summary>Manages the dynamic list of phrases that product names must not contain.</summary>
[ApiController]
[Route("api/v1/forbidden-phrases")]
[Produces("application/json")]
public sealed class ForbiddenPhrasesController(IForbiddenPhraseService phraseService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ForbiddenPhraseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ForbiddenPhraseDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await phraseService.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<ForbiddenPhraseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ForbiddenPhraseDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await phraseService.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [ProducesResponseType<ForbiddenPhraseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ForbiddenPhraseDto>> Add(ForbiddenPhraseRequest request, CancellationToken cancellationToken)
    {
        var created = await phraseService.AddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await phraseService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
