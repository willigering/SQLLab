using MySqlConnector;
using SQLLab.Engine;

namespace SQLLab;

internal static class MariaDbCatalog
{
    internal static async Task<IReadOnlyList<SqlTabelleInfo>> ReadAsync(MySqlConnection connection, CancellationToken ct)
    {
        var catalog = new Dictionary<string,List<SqlSpalte>>(StringComparer.Ordinal);
        using var command = connection.CreateCommand();
        // Nur echte, einspaltige Schlüssel im gewählten Schema; zusammengesetzte Beziehungen
        // werden nicht fälschlich als unabhängige 1:1-Beziehungen dargestellt.
        command.CommandText = """
            SELECT c.TABLE_NAME,c.COLUMN_NAME,c.COLUMN_TYPE,c.IS_NULLABLE,
                (c.COLUMN_KEY='PRI') AS is_pk,
                (SELECT CONCAT(k.REFERENCED_TABLE_NAME,'.',k.REFERENCED_COLUMN_NAME)
                 FROM information_schema.KEY_COLUMN_USAGE k
                 WHERE k.TABLE_SCHEMA=c.TABLE_SCHEMA AND k.TABLE_NAME=c.TABLE_NAME
                   AND k.COLUMN_NAME=c.COLUMN_NAME AND k.REFERENCED_TABLE_SCHEMA=c.TABLE_SCHEMA
                   AND k.REFERENCED_TABLE_NAME IS NOT NULL
                   AND (SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE q
                        WHERE q.CONSTRAINT_SCHEMA=k.CONSTRAINT_SCHEMA AND q.TABLE_NAME=k.TABLE_NAME
                          AND q.CONSTRAINT_NAME=k.CONSTRAINT_NAME)=1
                 ORDER BY k.CONSTRAINT_NAME LIMIT 1) AS referenced_column,
                (SELECT COUNT(*) FROM information_schema.STATISTICS s
                 WHERE s.TABLE_SCHEMA=c.TABLE_SCHEMA AND s.TABLE_NAME=c.TABLE_NAME
                   AND s.COLUMN_NAME=c.COLUMN_NAME AND s.NON_UNIQUE=0
                   AND (SELECT COUNT(*) FROM information_schema.STATISTICS x
                        WHERE x.TABLE_SCHEMA=s.TABLE_SCHEMA AND x.TABLE_NAME=s.TABLE_NAME
                          AND x.INDEX_NAME=s.INDEX_NAME)=1)>0 AS is_unique
            FROM information_schema.COLUMNS c
            JOIN information_schema.TABLES t ON t.TABLE_SCHEMA=c.TABLE_SCHEMA AND t.TABLE_NAME=c.TABLE_NAME
            WHERE c.TABLE_SCHEMA=DATABASE() AND t.TABLE_TYPE='BASE TABLE'
            ORDER BY c.TABLE_NAME,c.ORDINAL_POSITION
            """;
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            string table = reader.GetString(0);
            if (!catalog.TryGetValue(table, out var columns)) catalog[table] = columns = new();
            bool pk = reader.GetBoolean(4), unique = reader.GetBoolean(6);
            columns.Add(new SqlSpalte(reader.GetString(1), reader.GetString(2), reader.GetString(3) == "NO",
                pk, reader.IsDBNull(5) || (pk && !unique) ? null : reader.GetString(5), unique));
        }
        return catalog.Select(k => new SqlTabelleInfo(k.Key,k.Value)).ToArray();
    }
}
