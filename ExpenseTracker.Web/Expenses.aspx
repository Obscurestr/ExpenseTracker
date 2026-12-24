<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Expenses.aspx.cs" Inherits="ExpenseTracker.Web.Expenses" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Expense overview | Multi-currency Expense Tracker</title>
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <header class="topbar">
            <nav>
                <a href="AddExpense.aspx">New expense</a>
                <a href="Expenses.aspx" class="active">Overview</a>
            </nav>
        </header>

        <main class="content">
            <h1>Expense overview</h1>

            <div class="card filter">
                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="ddlUser" Text="User" />
                    <asp:DropDownList ID="ddlUser" runat="server" />
                </div>
                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="txtFrom" Text="From" />
                    <asp:TextBox ID="txtFrom" runat="server" TextMode="Date" />
                </div>
                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="txtTo" Text="To" />
                    <asp:TextBox ID="txtTo" runat="server" TextMode="Date" />
                </div>
                <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="button" OnClick="btnShow_Click" />
            </div>

            <asp:Literal ID="litMessage" runat="server" EnableViewState="false" />

            <div class="total">
                <span class="label">Total for the period</span>
                <asp:Label ID="lblTotal" runat="server" CssClass="amount" />
            </div>

            <div class="two-columns">
                <section class="card">
                    <h2>Expenses</h2>
                    <asp:GridView ID="gvExpenses" runat="server" AutoGenerateColumns="false" CssClass="table"
                        GridLines="None" EmptyDataText="No expenses in the selected period.">
                        <Columns>
                            <asp:BoundField DataField="ExpenseDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="Category" HeaderText="Category" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                            <asp:BoundField DataField="CurrencyCode" HeaderText="Currency" />
                            <asp:BoundField DataField="ExchangeRate" HeaderText="Rate" DataFormatString="{0:N4}" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                            <asp:BoundField DataField="AmountRSD" HeaderText="RSD" DataFormatString="{0:N2}" ItemStyle-CssClass="num strong" HeaderStyle-CssClass="num" />
                        </Columns>
                    </asp:GridView>
                </section>

                <section class="card">
                    <h2>By category</h2>
                    <asp:GridView ID="gvTotals" runat="server" AutoGenerateColumns="false" CssClass="table"
                        GridLines="None" EmptyDataText="—">
                        <Columns>
                            <asp:BoundField DataField="Category" HeaderText="Category" />
                            <asp:BoundField DataField="ExpenseCount" HeaderText="#" ItemStyle-CssClass="num" HeaderStyle-CssClass="num" />
                            <asp:BoundField DataField="TotalRSD" HeaderText="RSD" DataFormatString="{0:N2}" ItemStyle-CssClass="num strong" HeaderStyle-CssClass="num" />
                        </Columns>
                    </asp:GridView>
                </section>
            </div>
        </main>
    </form>
</body>
</html>
