using System.Text.Json;
using PdfForms.Core.Models;

namespace PdfForms.Core.Sessions;

/// <summary>
/// Stores each session as one JSON file: {sessionDir}/{sessionId}.json. Session ids are
/// GUIDs validated before they ever touch the filesystem, so a crafted id cannot escape the
/// directory.
/// </summary>
public sealed class FileSessionStore : ISessionStore
{
    private readonly string _dir;

    public FileSessionStore(string sessionDirectory)
    {
        _dir = sessionDirectory;
        Directory.CreateDirectory(_dir);
    }

    private string PathFor(string sessionId)
    {
        if (!Guid.TryParse(sessionId, out var g))
            throw new ArgumentException("Session id must be a GUID.", nameof(sessionId));
        return Path.Combine(_dir, g.ToString("D") + ".json");
    }

    public async Task<IReadOnlyList<SessionSummary>> ListAsync(CancellationToken ct = default)
    {
        var list = new List<SessionSummary>();
        foreach (var file in Directory.EnumerateFiles(_dir, "*.json"))
        {
            try
            {
                await using var fs = File.OpenRead(file);
                var s = await JsonSerializer.DeserializeAsync<FormSession>(fs, SessionJson.Options, ct);
                if (s is not null)
                    list.Add(new SessionSummary(s.SessionId, s.SourcePdfId, s.SourcePdfFileName,
                        s.Title, s.ModifiedUtc, s.Fields.Count));
            }
            catch (JsonException) { /* skip malformed files rather than failing the whole list */ }
        }
        return list.OrderByDescending(s => s.ModifiedUtc).ToList();
    }

    public async Task<FormSession?> GetAsync(string sessionId, CancellationToken ct = default)
    {
        var path = PathFor(sessionId);
        if (!File.Exists(path)) return null;
        await using var fs = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<FormSession>(fs, SessionJson.Options, ct);
    }

    public async Task<FormSession> SaveAsync(FormSession session, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(session.SessionId) || !Guid.TryParse(session.SessionId, out _))
        {
            session.SessionId = Guid.NewGuid().ToString("D");
            if (session.CreatedUtc == default) session.CreatedUtc = DateTimeOffset.UtcNow;
        }
        if (session.CreatedUtc == default) session.CreatedUtc = DateTimeOffset.UtcNow;
        session.ModifiedUtc = DateTimeOffset.UtcNow;

        var path = PathFor(session.SessionId);
        // write to a temp file then move, so a crash can't leave a half-written session
        var tmp = path + ".tmp";
        await using (var fs = File.Create(tmp))
            await JsonSerializer.SerializeAsync(fs, session, SessionJson.Options, ct);
        File.Move(tmp, path, overwrite: true);
        return session;
    }

    public Task<bool> DeleteAsync(string sessionId, CancellationToken ct = default)
    {
        var path = PathFor(sessionId);
        if (!File.Exists(path)) return Task.FromResult(false);
        File.Delete(path);
        return Task.FromResult(true);
    }
}
