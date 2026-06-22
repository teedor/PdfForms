using Microsoft.AspNetCore.Mvc;
using PdfForms.Core.Models;
using PdfForms.Core.Pdf;
using PdfForms.Web.Services;

namespace PdfForms.Web.Controllers;

[ApiController]
[Route("api/export")]
public sealed class ExportController : ControllerBase
{
    private readonly IBlankPdfCatalog _catalog;
    private readonly IPdfFlattener _flattener;

    public ExportController(IBlankPdfCatalog catalog, IPdfFlattener flattener)
    {
        _catalog = catalog;
        _flattener = flattener;
    }

    /// <summary>Bakes the posted values into the blank PDF and returns a flattened, non-editable copy.</summary>
    [HttpPost("{pdfId}")]
    public IActionResult Flatten(string pdfId, [FromBody] FormSession session)
    {
        if (!_catalog.TryGet(pdfId, out var pdf)) return NotFound();
        var bytes = _flattener.Flatten(pdf.FullPath, session);
        var downloadName = $"{pdf.DisplayName}-filled.pdf";
        return File(bytes, "application/pdf", downloadName);
    }
}
