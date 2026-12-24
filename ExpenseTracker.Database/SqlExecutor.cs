using System;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTracker.Database
{
    public class SqlExecutor
    {
        private readonly string _connectionString;
        private readonly DatabaseConnection _sharedConnection;

        public int CommandTimeout { get; set; }

        public SqlExecutor(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is not set.", "connectionString");
            }
            _connectionString = connectionString;
            CommandTimeout = 30;
        }

        public SqlExecutor(DatabaseConnection connection)
        {
            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            _sharedConnection = connection;
            CommandTimeout = 30;
        }

        public DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            return Execute<DataTable>(sql, CommandType.Text, parameters, FillTable);
        }

        public DataRow GetDataRow(string sql, params SqlParameter[] parameters)
        {
            DataTable table = GetDataTable(sql, parameters);
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            return Execute<int>(sql, CommandType.Text, parameters, command => command.ExecuteNonQuery());
        }

        public T ExecuteScalar<T>(string sql, params SqlParameter[] parameters)
        {
            object result = Execute<object>(sql, CommandType.Text, parameters, command => command.ExecuteScalar());
            return ConvertValue<T>(result);
        }

        public DataTable GetDataTableFromProcedure(string procedureName, params SqlParameter[] parameters)
        {
            return Execute<DataTable>(procedureName, CommandType.StoredProcedure, parameters, FillTable);
        }

        public int ExecuteProcedure(string procedureName, params SqlParameter[] parameters)
        {
            return Execute<int>(procedureName, CommandType.StoredProcedure, parameters, command => command.ExecuteNonQuery());
        }

        private TResult Execute<TResult>(string commandText, CommandType commandType,
                                         SqlParameter[] parameters, Func<SqlCommand, TResult> action)
        {
            try
            {
                if (_sharedConnection != null)
                {
                    _sharedConnection.Open();
                    return Run(_sharedConnection, commandText, commandType, parameters, action);
                }

                using (DatabaseConnection connection = new DatabaseConnection(_connectionString))
                {
                    connection.Open();
                    return Run(connection, commandText, commandType, parameters, action);
                }
            }
            catch (SqlException ex)
            {
                throw DataAccessException.FromSqlException(ex);
            }
        }

        private TResult Run<TResult>(DatabaseConnection connection, string commandText, CommandType commandType,
                                     SqlParameter[] parameters, Func<SqlCommand, TResult> action)
        {
            using (SqlCommand command = connection.CreateCommand(commandText, commandType, parameters))
            {
                command.CommandTimeout = CommandTimeout;
                try
                {
                    return action(command);
                }
                finally
                {
                    command.Parameters.Clear();
                }
            }
        }

        private static DataTable FillTable(SqlCommand command)
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private static T ConvertValue<T>(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return default(T);
            }

            Type target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T)System.Convert.ChangeType(value, target, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
