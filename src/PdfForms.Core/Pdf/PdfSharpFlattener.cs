using PdfForms.Core.Models;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfForms.Core.Pdf;

/// <summary>
/// Flattens by importing the blank's pages into a fresh, unencrypted document, stripping the
/// interactive widget annotations, and drawing each value with the bundled font at the widget
/// rectangle. Proven against the encrypted AES-256 example forms (opened with the empty user
/// password — no owner password required).
/// </summary>
public sealed class PdfSharpFlattener : IPdfFlattener
{
    public byte[] Flatten(string blankPdfPath, FormSession session)
    {
        EmbeddedFontResolver.EnsureRegistered();

        // Empty user password decrypts the AES-256 source for reading.
        using var src = PdfReader.Open(blankPdfPath, "", PdfDocumentOpenMode.Import);
        using var outDoc = new PdfDocument();

        // Group the values to draw by the page they appear on.
        var byPage = new Dictionary<int, List<(FormField field, FieldWidget widget)>>();
        foreach (var field in session.Fields)
        {
            if (string.IsNullOrEmpty(field.Value)) continue;
            foreach (var w in field.Widgets)
            {
                if (!byPage.TryGetValue(w.PageIndex, out var list))
                    byPage[w.PageIndex] = list = new();
                list.Add((field, w));
            }
        }

        for (int i = 0; i < src.PageCount; i++)
        {
            var page = outDoc.AddPage(src.Pages[i]);
            StripWidgetAnnotations(page);

            if (!byPage.TryGetValue(i, out var items)) continue;

            using var gfx = XGraphics.FromPdfPage(page);
            double pageHeight = page.Height.Point;
            foreach (var (field, w) in items)
                DrawField(gfx, field, w, pageHeight);
        }

        using var ms = new MemoryStream();
        outDoc.Save(ms, closeStream: false);
        return ms.ToArray();
    }

    private static void StripWidgetAnnotations(PdfPage page)
    {
        var annots = page.Annotations;
        for (int a = annots.Count - 1; a >= 0; a--)
        {
            if (annots[a].Elements.GetName("/Subtype") == "/Widget")
                annots.Remove(annots[a]);
        }
    }

    private static void DrawField(XGraphics gfx, FormField field, FieldWidget w, double pageHeight)
    {
        // PDF rect is bottom-left origin [x1,y1,x2,y2]; XGraphics is top-left.
        double x1 = w.Rect[0], y1 = w.Rect[1], x2 = w.Rect[2], y2 = w.Rect[3];
        double left = Math.Min(x1, x2);
        double width = Math.Abs(x2 - x1);
        double height = Math.Abs(y2 - y1);
        double top = pageHeight - Math.Max(y1, y2);

        double pad = FormLayout.PaddingPt;
        var inner = new XRect(left + pad, top + pad, Math.Max(0, width - 2 * pad), Math.Max(0, height - 2 * pad));

        double size = field.Da is { FontSize: > 0 } ? field.Da.FontSize : FormLayout.DefaultFontSizePt;
        var font = new XFont(FormFont.CssFamily, size, XFontStyleEx.Regular);
        var brush = new XSolidBrush(ColorOf(field.Da?.FontColor));

        switch (field.Type)
        {
            case "Btn":
                DrawCheckmark(gfx, inner, brush);
                break;
            case "Tx" when field.MultiLine:
                DrawMultiline(gfx, field.Value, font, brush, inner);
                break;
            default: // single-line Tx and Ch
                DrawSingleLine(gfx, field.Value, font, brush, inner);
                break;
        }
    }

    private static void DrawSingleLine(XGraphics gfx, string text, XFont font, XBrush brush, XRect inner)
    {
        // left aligned, vertically centred — matches the single-line input on screen
        var fmt = new XStringFormat { Alignment = XStringAlignment.Near, LineAlignment = XLineAlignment.Center };
        gfx.DrawString(text, font, brush, inner, fmt);
    }

    private static void DrawMultiline(XGraphics gfx, string text, XFont font, XBrush brush, XRect inner)
    {
        double lineHeight = font.Size * FormLayout.LineHeightFactor;
        double y = inner.Top;
        foreach (var line in WrapLines(gfx, text, font, inner.Width))
        {
            if (y + lineHeight > inner.Bottom + 0.5) break; // clip to the box (mirrors on-screen clamp)
            gfx.DrawString(line, font, brush, new XRect(inner.Left, y, inner.Width, lineHeight),
                new XStringFormat { Alignment = XStringAlignment.Near, LineAlignment = XLineAlignment.Near });
            y += lineHeight;
        }
    }

    private static IEnumerable<string> WrapLines(XGraphics gfx, string text, XFont font, double maxWidth)
    {
        foreach (var rawLine in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            if (rawLine.Length == 0) { yield return ""; continue; }
            var current = "";
            foreach (var word in SplitKeepingSpaces(rawLine))
            {
                var candidate = current + word;
                if (current.Length > 0 && gfx.MeasureString(candidate, font).Width > maxWidth)
                {
                    yield return current.TrimEnd();
                    current = word.TrimStart();
                }
                else
                {
                    current = candidate;
                }
            }
            yield return current.TrimEnd();
        }
    }

    private static IEnumerable<string> SplitKeepingSpaces(string line)
    {
        // yield words with their trailing space so wrapping preserves spacing
        int i = 0;
        while (i < line.Length)
        {
            int start = i;
            while (i < line.Length && line[i] != ' ') i++;
            while (i < line.Length && line[i] == ' ') i++;
            yield return line.Substring(start, i - start);
        }
    }

    private static void DrawCheckmark(XGraphics gfx, XRect inner, XBrush brush)
    {
        // simple X mark sized to the box
        double m = Math.Min(inner.Width, inner.Height) * 0.2;
        var pen = new XPen(((XSolidBrush)brush).Color, Math.Max(0.8, Math.Min(inner.Width, inner.Height) * 0.08));
        gfx.DrawLine(pen, inner.Left + m, inner.Top + m, inner.Right - m, inner.Bottom - m);
        gfx.DrawLine(pen, inner.Right - m, inner.Top + m, inner.Left + m, inner.Bottom - m);
    }

    private static XColor ColorOf(double[]? rgb)
    {
        if (rgb is { Length: 3 })
            return XColor.FromArgb(255, To255(rgb[0]), To255(rgb[1]), To255(rgb[2]));
        return XColors.Black;
    }

    private static int To255(double v) => Math.Clamp((int)Math.Round(v * 255), 0, 255);
}
