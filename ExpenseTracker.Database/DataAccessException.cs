using System;
using System.Data.SqlClient;

namespace ExpenseTracker.Database
{
    public enum DataAccessErrorKind
    {
        Other,
        ConnectionFailed,
        Timeout,
        UniqueViolation,
        ForeignKeyViolation,
        CheckViolation,
        NullViolation
    }

    public class DataAccessException : Exception
    {
        public DataAccessErrorKind Kind { get; private set; }
        public int SqlErrorNumber { get; private set; }

        public DataAccessException(string message, DataAccessErrorKind kind, int sqlErrorNumber, Exception inner)
            : base(message, inner)
        {
            Kind = kind;
            SqlErrorNumber = sqlErrorNumber;
        }

        public static DataAccessException FromSqlException(SqlException ex)
        {
            DataAccessErrorKind kind;
            string message;

            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    kind = DataAccessErrorKind.UniqueViolation;
                    message = "A record with the same unique value already exists.";
                    break;

                case 547:
                    if (ex.Message.IndexOf("CHECK", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        kind = DataAccessErrorKind.CheckViolation;
                        message = "A value does not satisfy a database rule.";
                    }
                    else
                    {
                        kind = DataAccessErrorKind.ForeignKeyViolation;
                        message = "The record references data that does not exist, or is referenced by other data.";
                    }
                    break;

                case 515:
                    kind = DataAccessErrorKind.NullViolation;
                    message = "A required value is missing.";
                    break;

                case -2:
                    kind = DataAccessErrorKind.Timeout;
                    message = "The database took too long to respond. Please try again.";
                    break;

                case -1:
                case 2:
                case 53:
                case 4060:
                case 18456:
                    kind = DataAccessErrorKind.ConnectionFailed;
                    message = "Cannot connect to the database.";
                    break;

                default:
                    kind = DataAccessErrorKind.Other;
                    message = "A database error occurred.";
                    break;
            }
            return new DataAccessException(message, kind, ex.Number, ex);
        }
    }
}