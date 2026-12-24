using System;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTracker.Database
{
    public static class SqlParam
    {
        public static SqlParameter Int(string name, int? value)
        {
            return Create(name, SqlDbType.Int, value);
        }

        public static SqlParameter NVarChar(string name, string value, int size)
        {
            SqlParameter parameter = Create(name, SqlDbType.NVarChar, value);
            parameter.Size = size;
            return parameter;
        }

        public static SqlParameter Char(string name, string value, int size)
        {
            SqlParameter parameter = Create(name, SqlDbType.Char, value);
            parameter.Size = size;
            return parameter;
        }

        public static SqlParameter Decimal(string name, decimal? value, byte precision, byte scale)
        {
            SqlParameter parameter = Create(name, SqlDbType.Decimal, value);
            parameter.Precision = precision;
            parameter.Scale = scale;
            return parameter;
        }

        public static SqlParameter Date(string name, DateTime? value)
        {
            return Create(name, SqlDbType.Date, value.HasValue ? (object)value.Value.Date : null);
        }

        private static SqlParameter Create(string name, SqlDbType type, object value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Parameter name is required.", "name");
            }

            return new SqlParameter(name.StartsWith("@") ? name : "@" + name, type)
            {
                Value = value ?? DBNull.Value
            };
        }
    }
}