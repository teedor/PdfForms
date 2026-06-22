using PdfForms.Core.Models;
using PdfForms.Web.Services;

namespace PdfForms.Web.Models;

public sealed class IndexViewModel
{
    public required IReadOnlyList<BlankPdf> Blanks { get; init; }
    public required IReadOnlyList<SessionSummary> Sessions { get; init; }
}
