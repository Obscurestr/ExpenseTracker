<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddExpense.aspx.cs" Inherits="ExpenseTracker.Web.AddExpense" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>New expense | Multi-currency Expense Tracker</title>
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <header class="topbar">
            <nav>
                <a href="AddExpense.aspx" class="active">New expense</a>
                <a href="Expenses.aspx">Overview</a>
            </nav>
        </header>

        <main class="content">
            <h1>New expense</h1>
            <p class="subtitle">Enter an amount in any currency. The exchange rate web service converts it to dinars using the rate on the expense date.</p>

            <asp:Literal ID="litMessage" runat="server" EnableViewState="false" />

            <div class="card form">
                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="ddlUser" Text="User" />
                    <asp:DropDownList ID="ddlUser" runat="server" />
                </div>

                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="ddlCategory" Text="Category" />
                    <asp:DropDownList ID="ddlCategory" runat="server" />
                    <asp:CompareValidator runat="server" ControlToValidate="ddlCategory" ValueToCompare="0"
                        Operator="NotEqual" ErrorMessage="Please select a category." CssClass="field-error" Display="Dynamic" />
                </div>

                <div class="field wide">
                    <asp:Label runat="server" AssociatedControlID="txtDescription" Text="Description" />
                    <asp:TextBox ID="txtDescription" runat="server" MaxLength="200" placeholder="e.g. Hotel in Budapest" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDescription"
                        ErrorMessage="Description is required." CssClass="field-error" Display="Dynamic" />
                </div>

                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="txtAmount" Text="Amount" />
                    <asp:TextBox ID="txtAmount" runat="server" inputmode="decimal" placeholder="0.00" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAmount"
                        ErrorMessage="Amount is required." CssClass="field-error" Display="Dynamic" />
                </div>

                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="ddlCurrency" Text="Currency" />
                    <asp:DropDownList ID="ddlCurrency" runat="server" />
                </div>

                <div class="field">
                    <asp:Label runat="server" AssociatedControlID="txtDate" Text="Date" />
                    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDate"
                        ErrorMessage="Date is required." CssClass="field-error" Display="Dynamic" />
                </div>

                <asp:Panel ID="pnlConversion" runat="server" CssClass="conversion wide" Visible="false">
                    <span class="label">Converted by the web service</span>
                    <asp:Literal ID="litConversion" runat="server" />
                </asp:Panel>

                <div class="buttons wide">
                    <asp:Button ID="btnConvert" runat="server" Text="Convert to RSD"
                        CssClass="button secondary" OnClick="btnConvert_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="Save expense"
                        CssClass="button" OnClick="btnSave_Click" />
                </div>
            </div>
        </main>
    </form>
</body>
</html>
