using PdfSharp.Fonts;

namespace PdfForms.Core.Pdf;

/// <summary>
/// Serves the single bundled font to PdfSharp for every request. PdfSharp has no default font
/// source on non-Windows hosts, so this must be assigned to
/// <see cref="GlobalFontSettings.FontResolver"/> once at startup (see <see cref="EnsureRegistered"/>).
/// </summary>
public sealed class EmbeddedFontResolver : IFontResolver
{
    private const string FaceName = "PdfFormMono#Regular";

    public byte[] GetFont(string faceName) => FormFont.Bytes;

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        => new FontResolverInfo(FaceName);

    private static bool _registered;
    private static readonly object Gate = new();

    /// <summary>Idempotently installs the resolver. Safe to call from DI setup or per request.</summary>
    public static void EnsureRegistered()
    {
        if (_registered) return;
        lock (Gate)
        {
            if (_registered) return;
            GlobalFontSettings.FontResolver = new EmbeddedFontResolver();
            _registered = true;
        }
    }
}
