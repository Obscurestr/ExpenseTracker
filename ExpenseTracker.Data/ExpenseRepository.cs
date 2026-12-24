using System;
using System.Data;
using ExpenseTracker.Database;

namespace ExpenseTracker.Data
{
    public class ExpenseRepository
    {
        private readonly SqlExecutor _db;

        public ExpenseRepository(string connectionString)
        {
            _db = new SqlExecutor(connectionString);
        }

        public int Insert(Expense expense)
        {
            const string sql = @"
INSERT INTO dbo.Expense (UserID, CategoryID, Description, Amount, CurrencyCode, ExchangeRate, AmountRSD, ExpenseDate)
VALUES (@UserID, @CategoryID, @Description, @Amount, @CurrencyCode, @ExchangeRate, @AmountRSD, @ExpenseDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            expense.ExpenseID = _db.ExecuteScalar<int>(sql,
                SqlParam.Int("@UserID", expense.UserID),
                SqlParam.Int("@CategoryID", expense.CategoryID),
                SqlParam.NVarChar("@Description", expense.Description.Trim(), Expense.MaxDescriptionLength),
                SqlParam.Decimal("@Amount", expense.Amount, 18, 2),
                SqlParam.Char("@CurrencyCode", expense.CurrencyCode, 3),
                SqlParam.Decimal("@ExchangeRate", expense.ExchangeRate, 18, 6),
                SqlParam.Decimal("@AmountRSD", expense.AmountRSD, 18, 2),
                SqlParam.Date("@ExpenseDate", expense.ExpenseDate));

            return expense.ExpenseID;
        }

        public bool Delete(int expenseID)
        {
            return _db.ExecuteNonQuery(
                "DELETE FROM dbo.Expense WHERE ExpenseID = @ExpenseID;",
                SqlParam.Int("@ExpenseID", expenseID)) == 1;
        }

        public DataTable GetExpenses(int userID, DateTime dateFrom, DateTime dateTo)
        {
            const string sql = @"
SELECT ExpenseID, ExpenseDate, Category, Description, Amount, CurrencyCode, ExchangeRate, AmountRSD
FROM dbo.vw_ExpenseOverview
WHERE UserID = @UserID AND ExpenseDate BETWEEN @From AND @To
ORDER BY ExpenseDate DESC, ExpenseID DESC;";

            return _db.GetDataTable(sql, Filter(userID, dateFrom, dateTo));
        }

        public DataTable GetTotalsByCategory(int userID, DateTime dateFrom, DateTime dateTo)
        {
            const string sql = @"
SELECT Category, COUNT(*) AS ExpenseCount, SUM(AmountRSD) AS TotalRSD
FROM dbo.vw_ExpenseOverview
WHERE UserID = @UserID AND ExpenseDate BETWEEN @From AND @To
GROUP BY Category
ORDER BY TotalRSD DESC;";

            return _db.GetDataTable(sql, Filter(userID, dateFrom, dateTo));
        }

        private static System.Data.SqlClient.SqlParameter[] Filter(int userID, DateTime dateFrom, DateTime dateTo)
        {
            return new[]
            {
                SqlParam.Int("@UserID", userID),
                SqlParam.Date("@From", dateFrom),
                SqlParam.Date("@To", dateTo)
            };
        }
    }
}
