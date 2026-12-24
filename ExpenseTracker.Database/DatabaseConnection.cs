using System;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTracker.Database
{
    public sealed class DatabaseConnection : IDisposable
    {
        private readonly SqlConnection _connection;
        private SqlTransaction _transaction;
        private bool _disposed;

        public DatabaseConnection(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("Connection string is not set.", "connectionString");
            }
            _connection = new SqlConnection(connectionString);
        }

        public bool IsOpen
        {
            get { return _connection.State == ConnectionState.Open; }
        }

        public bool InTransaction
        {
            get { return _transaction != null; }
        }

        public void Open()
        {
            ThrowIfDisposed();
            if (IsOpen) return;

            try
            {
                _connection.Open();
            }
            catch (SqlException ex)
            {
                throw DataAccessException.FromSqlException(ex);
            }
        }

        public void Close()
        {
            if (_transaction != null)
            {
                Rollback();
            }
            if (IsOpen)
            {
                _connection.Close();
            }
        }

        public void BeginTransaction()
        {
            BeginTransaction(IsolationLevel.ReadCommitted);
        }

        public void BeginTransaction(IsolationLevel isolationLevel)
        {
            ThrowIfDisposed();
            if (_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }
            Open();
            _transaction = _connection.BeginTransaction(isolationLevel);
        }

        public void Commit()
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("There is no transaction to commit.");
            }
            _transaction.Commit();
            EndTransaction();
        }

        public void Rollback()
        {
            if (_transaction == null) return;
            try
            {
                _transaction.Rollback();
            }
            finally
            {
                EndTransaction();
            }
        }

        internal SqlCommand CreateCommand(string commandText, CommandType commandType, SqlParameter[] parameters)
        {
            ThrowIfDisposed();
            if (string.IsNullOrWhiteSpace(commandText))
            {
                throw new ArgumentException("Command text is empty.", "commandText");
            }

            SqlCommand command = _connection.CreateCommand();
            command.CommandText = commandText;
            command.CommandType = commandType;
            command.Transaction = _transaction;

            if (parameters != null)
            {
                foreach (SqlParameter parameter in parameters)
                {
                    if (parameter != null)
                    {
                        command.Parameters.Add(parameter);
                    }
                }
            }
            return command;
        }

        private void EndTransaction()
        {
            _transaction.Dispose();
            _transaction = null;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("DatabaseConnection");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            try
            {
                Close();
            }
            finally
            {
                _connection.Dispose();
                _disposed = true;
            }
        }
    }
}
