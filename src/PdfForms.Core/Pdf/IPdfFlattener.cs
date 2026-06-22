using PdfForms.Core.Models;

namespace PdfForms.Core.Pdf;

/// <summary>Produces a flattened (non-editable) copy of a blank form filled with a session's values.</summary>
public interface IPdfFlattener
{
    /// <summary>
    /// Opens the blank PDF, removes the interactive widgets, draws each field's value in its
    /// place using the bundled font, and returns the bytes of an unencrypted, flattened PDF.
    /// </summary>
    /// <param name="blankPdfPath">Filesystem path to the blank source PDF.</param>
    /// <param name="session">The values to bake in (geometry comes from each field's Widgets).</param>
    byte[] Flatten(string blankPdfPath, FormSession session);
}
