using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Sdk.Sfc;
using Microsoft.SqlServer.Management.Smo;

namespace ApiDBMonitoring.Services;

/// <summary>
/// Gera backup de SQL Server como script .sql (schema + dados) no cliente,
/// usando SMO (SQL Management Objects). Não depende de permissão de pasta no servidor.
/// </summary>
public static class SqlServerBackupHelper
{
    public static void ScriptToFile(string connectionString, string file)
    {
        var sqlConn = new SqlConnection(connectionString);
        var serverConn = new ServerConnection(sqlConn);
        var server = new Server(serverConn);

        try
        {
            string dbName = sqlConn.Database;
            if (string.IsNullOrWhiteSpace(dbName) || dbName.Equals("master", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Banco não especificado na connection string. Informe 'Database=' ou 'Initial Catalog='.");

            var db = server.Databases[dbName];
            if (db == null)
                throw new Exception($"Banco '{dbName}' não encontrado no servidor.");

            var scripter = new Scripter(server)
            {
                Options =
                {
                    ScriptSchema = true,
                    ScriptData = true,
                    ScriptDrops = false,
                    WithDependencies = true,
                    Indexes = true,
                    DriAll = true,
                    Triggers = true,
                    IncludeHeaders = true,
                    ToFileOnly = true,
                    AppendToFile = false,
                    FileName = file,
                    Encoding = System.Text.Encoding.UTF8
                }
            };

            var urns = new List<Urn>();
            foreach (Table t in db.Tables)
                if (!t.IsSystemObject) urns.Add(t.Urn);
            foreach (Microsoft.SqlServer.Management.Smo.View v in db.Views)
                if (!v.IsSystemObject) urns.Add(v.Urn);
            foreach (StoredProcedure sp in db.StoredProcedures)
                if (!sp.IsSystemObject) urns.Add(sp.Urn);

            if (urns.Count == 0)
                throw new Exception($"Banco '{dbName}' não possui objetos para exportar.");

            scripter.EnumScript(urns.ToArray());
        }
        finally
        {
            if (serverConn.IsOpen)
                serverConn.Disconnect();
        }
    }
}
