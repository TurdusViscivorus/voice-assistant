using System.Globalization;
using Microsoft.Data.Sqlite;
using VoiceBridge.Abstractions;

namespace VoiceBridge.Infrastructure;

/// <summary>SQLite history store. Audio and provider credentials are intentionally never persisted.</summary>
public sealed class SqliteHistoryStore(string databasePath) : IHistoryStore
{
    private string ConnectionString => new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqliteConnection(ConnectionString); await connection.OpenAsync(cancellationToken);
        var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE IF NOT EXISTS History (Id TEXT PRIMARY KEY, Timestamp TEXT NOT NULL, RecognizedText TEXT NOT NULL, Translation TEXT NOT NULL, TargetLanguage INTEGER NOT NULL, ApplicationName TEXT);";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
    public async Task AddAsync(HistoryEntry entry, CancellationToken cancellationToken)
    {
        await InitializeAsync(cancellationToken); await using var c = new SqliteConnection(ConnectionString); await c.OpenAsync(cancellationToken);
        var cmd = c.CreateCommand(); cmd.CommandText = "INSERT INTO History VALUES ($id,$time,$recognized,$translation,$language,$app)";
        cmd.Parameters.AddWithValue("$id", entry.Id.ToString()); cmd.Parameters.AddWithValue("$time", entry.Timestamp.ToString("O")); cmd.Parameters.AddWithValue("$recognized", entry.RecognizedText); cmd.Parameters.AddWithValue("$translation", entry.Translation); cmd.Parameters.AddWithValue("$language", (int)entry.TargetLanguage); cmd.Parameters.AddWithValue("$app", (object?)entry.ApplicationName ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
    public async Task<IReadOnlyList<HistoryEntry>> SearchAsync(string? query, CancellationToken cancellationToken)
    {
        await InitializeAsync(cancellationToken); var result = new List<HistoryEntry>(); await using var c = new SqliteConnection(ConnectionString); await c.OpenAsync(cancellationToken);
        var cmd = c.CreateCommand(); cmd.CommandText = "SELECT Id,Timestamp,RecognizedText,Translation,TargetLanguage,ApplicationName FROM History WHERE $query = '' OR RecognizedText LIKE '%' || $query || '%' OR Translation LIKE '%' || $query || '%' ORDER BY Timestamp DESC"; cmd.Parameters.AddWithValue("$query", query ?? string.Empty);
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken); while (await reader.ReadAsync(cancellationToken)) result.Add(new HistoryEntry(Guid.Parse(reader.GetString(0)), DateTimeOffset.Parse(reader.GetString(1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind), reader.GetString(2), reader.GetString(3), (TranslationLanguage)reader.GetInt32(4), reader.IsDBNull(5) ? null : reader.GetString(5)));
        return result;
    }
}
