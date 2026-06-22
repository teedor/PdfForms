using System.Collections.Concurrent;

namespace PdfForms.Web.Services;

public sealed record BlankPdf(string Id, string FileName, string DisplayName, string FullPath, long SizeBytes);

/// <summary>Maps opaque ids to blank PDF files on disk, so controllers never build paths from
/// user input (no traversal). Ids are derived from the file name and stable across requests.</summary>
public interface IBlankPdfCatalog
{
    IReadOnlyList<BlankPdf> List();
    bool TryGet(string id, out BlankPdf pdf);
}

public sealed class BlankPdfCatalog : IBlankPdfCatalog
{
    private readonly string _dir;

    public BlankPdfCatalog(IWebHostEnvironment env, PdfFormsOptions options)
    {
        _dir = Path.IsPathRooted(options.BlankPdfDir)
            ? options.BlankPdfDir
            : Path.GetFullPath(Path.Combine(env.ContentRootPath, options.BlankPdfDir));
    }

    public IReadOnlyList<BlankPdf> List()
    {
        if (!Directory.Exists(_dir)) return Array.Empty<BlankPdf>();
        var result = new List<BlankPdf>();
        var seen = new ConcurrentDictionary<string, byte>();
        foreach (var path in Directory.EnumerateFiles(_dir, "*.pdf").OrderBy(p => p))
        {
            var name = Path.GetFileName(path);
            var id = MakeId(Path.GetFileNameWithoutExtension(name));
            if (!seen.TryAdd(id, 0)) continue; // ignore id collisions defensively
            result.Add(new BlankPdf(id, name, Path.GetFileNameWithoutExtension(name), path, new FileInfo(path).Length));
        }
        return result;
    }

    public bool TryGet(string id, out BlankPdf pdf)
    {
        pdf = List().FirstOrDefault(p => p.Id == id)!;
        return pdf is not null;
    }

    private static string MakeId(string stem)
    {
        Span<char> buf = stackalloc char[stem.Length];
        int n = 0;
        foreach (var c in stem)
            buf[n++] = char.IsLetterOrDigit(c) || c is '-' or '_' ? c : '-';
        return new string(buf[..n]);
    }
}
