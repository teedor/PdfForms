using Microsoft.AspNetCore.Mvc;
using PdfForms.Web.Models;
using PdfForms.Web.Services;

namespace PdfForms.Web.Controllers;

public sealed class PdfController : Controller
{
    private readonly IBlankPdfCatalog _catalog;

    public PdfController(IBlankPdfCatalog catalog) => _catalog = catalog;

    /// <summary>The editor host page for a blank PDF, optionally pre-filled from a saved session.</summary>
    [HttpGet("editor/{pdfId}")]
    public IActionResult Editor(string pdfId, [FromQuery] string? sessionId)
    {
        if (!_catalog.TryGet(pdfId, out var pdf)) return NotFound();
        return View(new EditorViewModel
        {
            PdfId = pdf.Id,
            FileName = pdf.FileName,
            DisplayName = pdf.DisplayName,
            PdfBytesUrl = Url.Action(nameof(Bytes), "Pdf", new { pdfId = pdf.Id })!,
            SessionId = sessionId,
        });
    }

    /// <summary>Streams the raw blank PDF bytes for PDF.js to render.</summary>
    [HttpGet("pdf/{pdfId}/bytes")]
    public IActionResult Bytes(string pdfId)
    {
        if (!_catalog.TryGet(pdfId, out var pdf)) return NotFound();
        Response.Headers.CacheControl = "private, max-age=3600";
        return PhysicalFile(pdf.FullPath, "application/pdf");
    }
}
