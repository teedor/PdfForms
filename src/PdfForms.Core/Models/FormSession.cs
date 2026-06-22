namespace PdfForms.Core.Models;

/// <summary>
/// A saved fill of a PDF form: the source PDF plus every field's value, keyed by the
/// fully-qualified field name. One value per name even when the name has many widgets,
/// which is what makes duplicate-name fields impossible to desync.
/// This type is the on-disk JSON contract shared by the JS editor and the flattener.
/// </summary>
public sealed class FormSession
{
    public int SchemaVersion { get; set; } = 1;
    public string SessionId { get; set; } = "";

    /// <summary>Catalog key of the blank source PDF (not a file path).</summary>
    public string SourcePdfId { get; set; } = "";
    public string SourcePdfFileName { get; set; } = "";

    /// <summary>Optional user-facing label for the draft.</summary>
    public string? Title { get; set; }

    public DateTimeOffset CreatedUtc { get; set; }
    public DateTimeOffset ModifiedUtc { get; set; }

    /// <summary>One entry per unique field name.</summary>
    public List<FormField> Fields { get; set; } = new();
}
