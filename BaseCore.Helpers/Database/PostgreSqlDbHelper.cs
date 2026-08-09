using System.Data;
using System.Globalization;
using System.Reflection;
using Npgsql;

namespace BaseCore.Helpers.HandleDatabase;

/// <summary>
/// ADO.NET helper for PostgreSQL. Query methods named *SP call a PostgreSQL
/// function with SELECT; non-query methods named *SP call a procedure with CALL.
/// </summary>
public sealed class PostgreSqlDbHelper : IDisposable, IAsyncDisposable
{
    private string _connectionString;
    private NpgsqlConnection? _connectionToDb;

    public PostgreSqlDbHelper(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));

        _connectionString = connectionString;
    }

    public string ConnectionString
    {
        get => _connectionString;
        set => _connectionString = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Connection string cannot be empty.", nameof(value))
            : value;
    }

    public NpgsqlConnection? ConnectionToDb
    {
        get => _connectionToDb;
        set => _connectionToDb = value;
    }

    public void Open()
    {
        if (_connectionToDb?.State == ConnectionState.Open) return;
        _connectionToDb = OpenConnection();
    }

    public async Task OpenAsync(CancellationToken cancellationToken = default)
    {
        if (_connectionToDb?.State == ConnectionState.Open) return;
        _connectionToDb = await OpenConnectionAsync(cancellationToken);
    }

    public void Close()
    {
        _connectionToDb?.Close();
        _connectionToDb?.Dispose();
        _connectionToDb = null;
    }

    public async Task CloseAsync()
    {
        if (_connectionToDb is null) return;
        await _connectionToDb.CloseAsync();
        await _connectionToDb.DisposeAsync();
        _connectionToDb = null;
    }

    public NpgsqlConnection OpenConnection()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public async Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    public NpgsqlDataReader ExecuteReader(string commandText, params NpgsqlParameter[] parameters)
    {
        var command = CreateTextCommand(commandText, parameters);
        AttachConnection(command);
        return command.ExecuteReader(ReaderBehavior(command.Connection!));
    }

    public async Task<NpgsqlDataReader> ExecuteReaderAsync(
        string commandText,
        IEnumerable<NpgsqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        var command = CreateTextCommand(commandText, parameters);
        AttachConnection(command);
        return await command.ExecuteReaderAsync(ReaderBehavior(command.Connection!), cancellationToken);
    }

    public DataTable GetDataTable(string sql, params NpgsqlParameter[] parameters) =>
        GetDataTable(CreateTextCommand(sql, parameters));

    public DataTable GetDataTable(NpgsqlCommand command)
    {
        var ownsConnection = AttachConnection(command);
        try
        {
            using var reader = command.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
        finally
        {
            if (ownsConnection) command.Connection?.Dispose();
        }
    }

    public async Task<DataTable> GetDataTableAsync(
        string sql,
        IEnumerable<NpgsqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await using var command = CreateTextCommand(sql, parameters);
        var ownsConnection = AttachConnection(command);
        try
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var table = new DataTable();
            table.Load(reader);
            return table;
        }
        finally
        {
            if (ownsConnection && command.Connection is not null)
                await command.Connection.DisposeAsync();
        }
    }

    public object? ExecuteScalar(string sql, params NpgsqlParameter[] parameters) =>
        ExecuteScalar(CreateTextCommand(sql, parameters));

    public object? ExecuteScalar(NpgsqlCommand command)
    {
        var ownsConnection = AttachConnection(command);
        try { return command.ExecuteScalar(); }
        finally { if (ownsConnection) command.Connection?.Dispose(); }
    }

    public async Task<object?> ExecuteScalarAsync(
        string sql,
        IEnumerable<NpgsqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await using var command = CreateTextCommand(sql, parameters);
        var ownsConnection = AttachConnection(command);
        try { return await command.ExecuteScalarAsync(cancellationToken); }
        finally
        {
            if (ownsConnection && command.Connection is not null)
                await command.Connection.DisposeAsync();
        }
    }

    public int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters) =>
        ExecuteNonQuery(CreateTextCommand(sql, parameters));

    public int ExecuteNonQuery(NpgsqlCommand command, int? timeout = null)
    {
        var ownsConnection = AttachConnection(command);
        if (timeout.HasValue) command.CommandTimeout = timeout.Value;
        try { return command.ExecuteNonQuery(); }
        finally { if (ownsConnection) command.Connection?.Dispose(); }
    }

    public async Task<int> ExecuteNonQueryAsync(
        string sql,
        IEnumerable<NpgsqlParameter>? parameters = null,
        int? timeout = null,
        CancellationToken cancellationToken = default)
    {
        await using var command = CreateTextCommand(sql, parameters);
        var ownsConnection = AttachConnection(command);
        if (timeout.HasValue) command.CommandTimeout = timeout.Value;
        try { return await command.ExecuteNonQueryAsync(cancellationToken); }
        finally
        {
            if (ownsConnection && command.Connection is not null)
                await command.Connection.DisposeAsync();
        }
    }

    public DataTable GetDataTableSP(string functionName, params NpgsqlParameter[] parameters) =>
        GetDataTable(CreateFunctionCommand(functionName, parameters));

    public List<T> GetListSP<T>(string functionName, params NpgsqlParameter[] parameters) where T : new() =>
        GetList<T>(CreateFunctionCommand(functionName, parameters));

    public List<T> GetListSP<T>(string functionName, out int respon, params NpgsqlParameter[] parameters) where T : new()
    {
        var result = GetListSP<T>(functionName, parameters);
        respon = GetResponseCode(result.FirstOrDefault());
        return result;
    }

    public List<T> GetListSP<T>(string functionName, out int totalRecord, out int respon,
        params NpgsqlParameter[] parameters) where T : new()
    {
        var result = GetListSP<T>(functionName, parameters);
        var first = result.FirstOrDefault();
        totalRecord = GetIntProperty(first, "TotalRecord", 0);
        respon = GetResponseCode(first);
        return result;
    }

    public Task<List<T>> GetListSPAsync<T>(
        string functionName,
        IEnumerable<NpgsqlParameter>? parameters = null,
        CancellationToken cancellationToken = default) where T : new()
    {
        var parameterList = parameters?.ToArray() ?? [];
        return GetListAsync<T>(CreateFunctionCommand(functionName, parameterList), cancellationToken);
    }

    public T? GetInstanceSP<T>(string functionName, params NpgsqlParameter[] parameters) where T : new() =>
        GetInstance<T>(CreateFunctionCommand(functionName, parameters));

    public T? GetInstanceSP<T>(string functionName, out int respon, params NpgsqlParameter[] parameters) where T : new()
    {
        var result = GetInstanceSP<T>(functionName, parameters);
        respon = GetResponseCode(result);
        return result;
    }

    public async Task<T?> GetInstanceSPAsync<T>(
        string functionName,
        IEnumerable<NpgsqlParameter>? parameters = null,
        CancellationToken cancellationToken = default) where T : new()
    {
        var result = await GetListSPAsync<T>(functionName, parameters, cancellationToken);
        return result.FirstOrDefault();
    }

    public object? ExecuteScalarSP(string functionName, params NpgsqlParameter[] parameters) =>
        ExecuteScalar(CreateFunctionCommand(functionName, parameters, scalar: true));

    public object? ExecuteScalarSP(string functionName, out int respon, params NpgsqlParameter[] parameters)
    {
        var result = ExecuteScalarSP(functionName, parameters);
        respon = result is null || result == DBNull.Value ? -500 : Convert.ToInt32(result);
        return result;
    }

    public async Task<object?> ExecuteScalarSPAsync(
        string functionName,
        IEnumerable<NpgsqlParameter>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        var parameterList = parameters?.ToArray() ?? [];
        await using var command = CreateFunctionCommand(functionName, parameterList, scalar: true);
        var ownsConnection = AttachConnection(command);
        try { return await command.ExecuteScalarAsync(cancellationToken); }
        finally
        {
            if (ownsConnection && command.Connection is not null)
                await command.Connection.DisposeAsync();
        }
    }

    public int ExecuteNonQuerySP(string procedureName, params NpgsqlParameter[] parameters) =>
        ExecuteNonQuery(CreateProcedureCommand(procedureName, parameters));

    public int ExecuteNonQuerySP(string procedureName, int timeout, params NpgsqlParameter[] parameters) =>
        ExecuteNonQuery(CreateProcedureCommand(procedureName, parameters), timeout);

    public List<T> GetList<T>(string sql, params NpgsqlParameter[] parameters) where T : new() =>
        GetList<T>(CreateTextCommand(sql, parameters));

    public List<T> GetList<T>(NpgsqlCommand command) where T : new()
    {
        var ownsConnection = AttachConnection(command);
        try
        {
            using var reader = command.ExecuteReader();
            var result = new List<T>();
            while (reader.Read()) result.Add(MapRecord<T>(reader));
            return result;
        }
        finally
        {
            if (ownsConnection) command.Connection?.Dispose();
        }
    }

    private async Task<List<T>> GetListAsync<T>(
        NpgsqlCommand command,
        CancellationToken cancellationToken) where T : new()
    {
        await using (command)
        {
            var ownsConnection = AttachConnection(command);
            try
            {
                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                var result = new List<T>();
                while (await reader.ReadAsync(cancellationToken)) result.Add(MapRecord<T>(reader));
                return result;
            }
            finally
            {
                if (ownsConnection && command.Connection is not null)
                    await command.Connection.DisposeAsync();
            }
        }
    }

    public T? GetInstance<T>(string sql, params NpgsqlParameter[] parameters) where T : new() =>
        GetInstance<T>(CreateTextCommand(sql, parameters));

    public T? GetInstance<T>(NpgsqlCommand command) where T : new()
    {
        var ownsConnection = AttachConnection(command);
        try
        {
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapRecord<T>(reader) : default;
        }
        finally
        {
            if (ownsConnection) command.Connection?.Dispose();
        }
    }

    private NpgsqlCommand CreateTextCommand(string sql, IEnumerable<NpgsqlParameter>? parameters)
    {
        var command = new NpgsqlCommand(sql);
        AddParameters(command, parameters);
        return command;
    }

    private NpgsqlCommand CreateFunctionCommand(
        string functionName,
        IReadOnlyCollection<NpgsqlParameter> parameters,
        bool scalar = false)
    {
        ValidateDatabaseObjectName(functionName);
        var inputParameters = parameters
            .Where(parameter => parameter.Direction is ParameterDirection.Input or ParameterDirection.InputOutput)
            .ToArray();
        var arguments = string.Join(", ", inputParameters.Select((p, i) => ParameterPlaceholder(p, i)));
        var sql = scalar
            ? $"SELECT {functionName}({arguments})"
            : $"SELECT * FROM {functionName}({arguments})";
        return CreateTextCommand(sql, parameters);
    }

    private NpgsqlCommand CreateProcedureCommand(
        string procedureName,
        IReadOnlyCollection<NpgsqlParameter> parameters)
    {
        ValidateDatabaseObjectName(procedureName);
        var arguments = string.Join(", ", parameters.Select((p, i) => ParameterPlaceholder(p, i)));
        return CreateTextCommand($"CALL {procedureName}({arguments})", parameters);
    }

    private bool AttachConnection(NpgsqlCommand command)
    {
        if (command.Connection is not null) return false;
        if (_connectionToDb is not null)
        {
            command.Connection = _connectionToDb;
            return false;
        }

        command.Connection = OpenConnection();
        return true;
    }

    private CommandBehavior ReaderBehavior(NpgsqlConnection connection) =>
        ReferenceEquals(connection, _connectionToDb) ? CommandBehavior.Default : CommandBehavior.CloseConnection;

    private static void AddParameters(NpgsqlCommand command, IEnumerable<NpgsqlParameter>? parameters)
    {
        if (parameters is null) return;
        command.Parameters.AddRange(parameters.ToArray());
    }

    private static string ParameterPlaceholder(NpgsqlParameter parameter, int index)
    {
        var name = parameter.ParameterName.TrimStart('@', ':');
        if (string.IsNullOrWhiteSpace(name)) name = $"p{index}";
        parameter.ParameterName = name;
        return $"@{name}";
    }

    private static void ValidateDatabaseObjectName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Split('.').Any(part => part.Length == 0 || part.Any(ch => !(char.IsLetterOrDigit(ch) || ch == '_'))))
            throw new ArgumentException("Invalid PostgreSQL function or procedure name.", nameof(name));
    }

    private static T MapRecord<T>(IDataRecord record) where T : new()
    {
        var result = new T();
        var properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanWrite)
            .ToDictionary(property => property.Name, StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < record.FieldCount; i++)
        {
            if (!properties.TryGetValue(record.GetName(i), out var property) || record.IsDBNull(i)) continue;

            var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            var value = record.GetValue(i);
            if (!targetType.IsInstanceOfType(value))
                value = targetType.IsEnum
                    ? Enum.ToObject(targetType, value)
                    : Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);

            property.SetValue(result, value);
        }

        return result;
    }

    private static int GetResponseCode<T>(T? result)
    {
        if (result is null) return 200;

        var property = typeof(T).GetProperty(
            "ResCode",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
        if (property is null)
            throw new InvalidOperationException($"{typeof(T).Name} must contain a ResCode property.");

        var value = property.GetValue(result);
        return value is null || value == DBNull.Value ? -500 : Convert.ToInt32(value);
    }

    private static int GetIntProperty<T>(T? result, string propertyName, int defaultValue)
    {
        if (result is null) return defaultValue;

        var property = typeof(T).GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
        if (property is null)
            throw new InvalidOperationException($"{typeof(T).Name} must contain a {propertyName} property.");

        var value = property.GetValue(result);
        return value is null || value == DBNull.Value ? defaultValue : Convert.ToInt32(value);
    }

    public void Dispose() => Close();
    public ValueTask DisposeAsync() => new(CloseAsync());
}
