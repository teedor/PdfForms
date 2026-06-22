namespace PdfForms.Web.Models;

public sealed class EditorViewModel
{
    public required string PdfId { get; init; }
    public required string FileName { get; init; }
    public required string DisplayName { get; init; }
    public required string PdfBytesUrl { get; init; }
    public string? SessionId { get; init; }
}
