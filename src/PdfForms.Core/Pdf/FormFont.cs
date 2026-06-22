using System.Reflection;

namespace PdfForms.Core.Pdf;

/// <summary>
/// The single bundled font used everywhere — measured in the browser (via @font-face) and
/// embedded in the flattened PDF — so what the user sees equals what is printed, on every OS
/// and viewer, regardless of the messy fonts declared inside the source forms.
/// Swap the bundled .ttf and update <see cref="ResourceName"/>/<see cref="CssFamily"/> to
/// change the typeface; nothing else needs to change.
/// </summary>
public static class FormFont
{
    /// <summary>Family name exposed to PdfSharp's resolver and used by the @font-face in the editor.</summary>
    public const string CssFamily = "PdfFormMono";

    /// <summary>File name of the bundled font (also the wwwroot/fonts file the browser loads).</summary>
    public const string FileName = "JetBrainsMono-Regular.ttf";

    private const string ResourceName = "PdfForms.Core.Fonts.JetBrainsMono-Regular.ttf";

    private static byte[]? _bytes;

    /// <summary>Raw bytes of the bundled TTF (cached).</summary>
    public static byte[] Bytes => _bytes ??= Load();

    private static byte[] Load()
    {
        var asm = Assembly.GetExecutingAssembly();
        using var s = asm.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded font '{ResourceName}' not found.");
        using var ms = new MemoryStream();
        s.CopyTo(ms);
        return ms.ToArray();
    }
}
