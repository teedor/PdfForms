namespace PdfForms.Core.Pdf;

/// <summary>
/// Text-layout constants shared by the on-screen editor and the flattener. These MUST stay in
/// sync with the matching values in the browser overflow/overlay engine, otherwise text that
/// fits on screen could overflow when flattened (or vice-versa). The JS side references these
/// same numbers (see wwwroot/js/pdf-form-editor/overflow.js).
/// </summary>
public static class FormLayout
{
    /// <summary>Inner padding inside a field box, in PDF points (== CSS px at scale 1).</summary>
    public const double PaddingPt = 2.0;

    /// <summary>Line height as a multiple of font size (for multiline wrapping).</summary>
    public const double LineHeightFactor = 1.15;

    /// <summary>Font size used when a field declares none (or 0 = auto), in points.</summary>
    public const double DefaultFontSizePt = 9.0;
}
