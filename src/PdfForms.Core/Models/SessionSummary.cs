namespace PdfForms.Core.Models;

/// <summary>Lightweight projection of a saved session for list views.</summary>
public sealed record SessionSummary(
    string SessionId,
    string SourcePdfId,
    string SourcePdfFileName,
    string? Title,
    DateTimeOffset ModifiedUtc,
    int FieldCount);
