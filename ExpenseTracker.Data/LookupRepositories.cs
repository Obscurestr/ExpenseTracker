using System.Data;
using ExpenseTracker.Database;

namespace ExpenseTracker.Data
{
    public class UserRepository
    {
        private readonly SqlExecutor _db;

        public UserRepository(string connectionString)
        {
            _db = new SqlExecutor(connectionString);
        }

        public DataTable GetAll()
        {
            return _db.GetDataTable(
                "SELECT UserID, FirstName + N' ' + LastName AS FullName FROM dbo.AppUser ORDER BY LastName, FirstName;");
        }
    }

    public class CategoryRepository
    {
        private readonly SqlExecutor _db;

        public CategoryRepository(string connectionString)
        {
            _db = new SqlExecutor(connectionString);
        }

        public DataTable GetAll()
        {
            return _db.GetDataTable("SELECT CategoryID, Name FROM dbo.Category ORDER BY CASE WHEN Name = N'Other' THEN 1 ELSE 0 END, Name;");
        }
    }

    public class CurrencyRepository
    {
        private readonly SqlExecutor _db;

        public CurrencyRepository(string connectionString)
        {
            _db = new SqlExecutor(connectionString);
        }

        public DataTable GetAll()
        {
            return _db.GetDataTable(
                "SELECT CurrencyCode, CurrencyCode + N' - ' + Name AS DisplayName FROM dbo.Currency " +
                "ORDER BY CASE CurrencyCode WHEN 'RSD' THEN 0 WHEN 'EUR' THEN 1 ELSE 2 END, CurrencyCode;");
        }
    }
}
