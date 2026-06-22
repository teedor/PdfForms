using Microsoft.AspNetCore.Mvc;
using PdfForms.Core.Models;
using PdfForms.Core.Sessions;

namespace PdfForms.Web.Controllers;

[ApiController]
[Route("api/sessions")]
public sealed class SessionController : ControllerBase
{
    private readonly ISessionStore _store;

    public SessionController(ISessionStore store) => _store = store;

    [HttpGet]
    public async Task<IReadOnlyList<SessionSummary>> List(CancellationToken ct)
        => await _store.ListAsync(ct);

    [HttpGet("{id}")]
    public async Task<ActionResult<FormSession>> Get(string id, CancellationToken ct)
    {
        var session = await _store.GetAsync(id, ct);
        return session is null ? NotFound() : session;
    }

    [HttpPost]
    public async Task<ActionResult<FormSession>> Save([FromBody] FormSession session, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(session.SourcePdfId))
            return BadRequest("sourcePdfId is required.");
        var saved = await _store.SaveAsync(session, ct);
        return saved;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
        => await _store.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
