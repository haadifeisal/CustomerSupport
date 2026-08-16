using Npgsql;

namespace CustomerSupport.Api.Configuration;

public sealed class ConnectionStringOptions
{
    public const string SectionName = "ConnectionString";

    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 5432;
    public string Database { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string SslMode { get; init; } = "Prefer";

    public string ToConnectionString()
    {
        if (string.IsNullOrWhiteSpace(Host) ||
            string.IsNullOrWhiteSpace(Database) ||
            string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password) ||
            Port is < 1 or > 65535)
        {
            throw new InvalidOperationException(
                "ConnectionString configuration must include Host, Database, Username, Password, and a valid Port.");
        }

        return new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Database = Database,
            Username = Username,
            Password = Password,
            SslMode = Enum.Parse<SslMode>(SslMode, ignoreCase: true)
        }.ConnectionString;
    }
}
