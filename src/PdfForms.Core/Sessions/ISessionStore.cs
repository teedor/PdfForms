using PdfForms.Core.Models;

namespace PdfForms.Core.Sessions;

/// <summary>Persistence for saved form sessions. The harness uses a file-backed implementation;
/// a production host can swap in a database-backed one without touching the editor or flattener.</summary>
public interface ISessionStore
{
    Task<IReadOnlyList<SessionSummary>> ListAsync(CancellationToken ct = default);
    Task<FormSession?> GetAsync(string sessionId, CancellationToken ct = default);

    /// <summary>Creates or updates a session. Assigns a new id/CreatedUtc when missing, always stamps ModifiedUtc.</summary>
    Task<FormSession> SaveAsync(FormSession session, CancellationToken ct = default);

    Task<bool> DeleteAsync(string sessionId, CancellationToken ct = default);
}
