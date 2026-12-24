using System.Data;
using System.Web.UI.WebControls;
using ExpenseTracker.Data;

namespace ExpenseTracker.Views
{
    public class LookupView
    {
        private readonly string _connectionString;

        public LookupView(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void FillUsers(DropDownList list)
        {
            DataTable data = new UserRepository(_connectionString).GetAll();
            Fill(list, data, "FullName", "UserID", null);
        }

        public void FillCategories(DropDownList list)
        {
            DataTable data = new CategoryRepository(_connectionString).GetAll();
            Fill(list, data, "Name", "CategoryID", "-- select a category --");
        }

        public void FillCurrencies(DropDownList list)
        {
            DataTable data = new CurrencyRepository(_connectionString).GetAll();
            Fill(list, data, "DisplayName", "CurrencyCode", null);
        }

        private static void Fill(DropDownList list, DataTable data, string textField, string valueField, string placeholder)
        {
            list.Items.Clear();
            list.DataSource = data;
            list.DataTextField = textField;
            list.DataValueField = valueField;
            list.DataBind();

            if (placeholder != null)
            {
                list.Items.Insert(0, new ListItem(placeholder, "0"));
            }
        }
    }
}
