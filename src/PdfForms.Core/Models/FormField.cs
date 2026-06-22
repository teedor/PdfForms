namespace PdfForms.Core.Models;

/// <summary>
/// One unique form field and its current value, plus the constraints and widget geometry
/// needed to re-validate on load and to draw the value when flattening.
/// </summary>
public sealed class FormField
{
    /// <summary>Fully-qualified field name — the sync key.</summary>
    public string Name { get; set; } = "";

    /// <summary>"Tx" (text), "Btn" (checkbox/radio), or "Ch" (choice).</summary>
    public string Type { get; set; } = "Tx";

    /// <summary>
    /// Text value; for a checkbox the export value (e.g. "On") or "Off"; for a radio group
    /// the selected widget's export value.
    /// </summary>
    public string Value { get; set; } = "";

    public bool MultiLine { get; set; }
    public int MaxLen { get; set; }
    public bool Comb { get; set; }
    public bool ReadOnly { get; set; }

    /// <summary>Default appearance hints captured from the PDF (font family is NOT trusted — see font policy).</summary>
    public FieldAppearance? Da { get; set; }

    /// <summary>Every place this field appears, used for flattening and traceability.</summary>
    public List<FieldWidget> Widgets { get; set; } = new();
}

/// <summary>Captured DA info. Only <see cref="FontSize"/> is honoured; family is always forced.</summary>
public sealed class FieldAppearance
{
    public double FontSize { get; set; }
    public string? FontName { get; set; }
    public double[]? FontColor { get; set; }
}

/// <summary>A single widget placement of a field on a page.</summary>
public sealed class FieldWidget
{
    public string Id { get; set; } = "";
    public int PageIndex { get; set; }

    /// <summary>PDF user-space rectangle [x1, y1, x2, y2], bottom-left origin.</summary>
    public double[] Rect { get; set; } = new double[4];
}
