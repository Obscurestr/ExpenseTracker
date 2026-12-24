[README (4).md](https://github.com/user-attachments/files/36824527/README.4.md)
# Multi-currency Expense Tracker

A layered C# web application for recording expenses in different currencies, converting them into Serbian dinars (RSD) using date-specific exchange rates, and analyzing spending by user, period, and category.

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white)
![.NET Framework 4.8](https://img.shields.io/badge/.NET_Framework-4.8-512BD4)
![ASP.NET Web Forms](https://img.shields.io/badge/ASP.NET-Web_Forms-0078D4)
![SQL Server](https://img.shields.io/badge/SQL_Server-Data_Access-CC2927)
![SOAP](https://img.shields.io/badge/SOAP-ASMX-0F6E5C)
![XML](https://img.shields.io/badge/XML-XSD_Validation-ED8B00)

## Overview

The project solves a common reporting problem: expenses entered in different currencies cannot be meaningfully aggregated without first normalizing them to a common currency. Expense Tracker retains the original amount, currency and exchange rate, alongside the converted RSD value so that transaction history and category totals are comparable.

## Features

- Record expenses with a user, category, description, amount, currency and date.
- Preview the converted RSD amount before saving.
- Retrieve date-specific exchange rates from a dedicated SOAP web service.
- Use the most recent available rate date on or before the expense date.
- Validate exchange-rate XML using an XSD schema.
- Store original and converted amounts in SQL Server using parameterized queries.
- Filter the expense overview by user and date range.
- Display detailed expense history, total spending and grouped category totals.
- Handle invalid input and data-access errors.

## Application previews

> These are **source-based UI reconstructions** with fictional demo data, not screenshots of a running application. They follow the layout, controls and colors in the repository's ASPX pages and CSS. Replace these previews with actual screenshots from your local installation before presenting them as runtime evidence.

### New expense and conversion

The entry page includes a conversion preview and a separate save action.

![New expense form, illustrative UI reconstruction](docs/screenshots/new-expense-preview.png)

### Expense overview

The reporting page shows total spending in RSD, an expense table and a category summary for the selected user and period.

![Expense overview, illustrative UI reconstruction](docs/screenshots/expense-overview-preview.png)

### Example spending distribution

The graph below illustrates how category totals can be visualized using the same synthetic example data shown above. The current web interface displays category totals as a table; this bar chart is a documentation example, not an implemented in-app chart.

![Example spending by category in RSD](docs/screenshots/category-spending-example.png)

## Architecture

The solution separates the web interface, presentation helpers, expense business logic, database access and exchange-rate service into five projects.

```mermaid
flowchart TD
    U["User / browser"] --> W["ExpenseTracker.Web<br/>ASP.NET Web Forms"]
    W --> V["ExpenseTracker.Views<br/>Formatting and UI helpers"]
    W --> D["ExpenseTracker.Data<br/>Expense service and repositories"]
    V --> D
    D --> B["ExpenseTracker.Database<br/>ADO.NET / SQL executor"]
    B --> S[("SQL Server")]
    D -->|"SOAP request / response"| E["ExpenseTracker.ExchangeRates<br/>ASMX web service"]
    E --> X[("ExchangeRates.xml")]
    E --> Y["ExchangeRates.xsd"]
```

| Project | Responsibility |
| --- | --- |
| `ExpenseTracker.Web` | Expense entry, conversion preview, filtering, overview and page-level events. |
| `ExpenseTracker.Views` | Presentation helpers for formatting output and binding user-facing controls. |
| `ExpenseTracker.Data` | Domain model, calculation and persistence orchestration, currency converter and repositories. |
| `ExpenseTracker.Database` | Database connection management, typed SQL parameters, execution and exception handling. |
| `ExpenseTracker.ExchangeRates` | ASMX SOAP endpoint, XML rate lookup, validation and currency conversion. |

## Expense processing workflow

```mermaid
flowchart TD
    A["Enter expense information"] --> B{"Input valid?"}
    B -->|No| C["Display validation errors"]
    B -->|Yes| D["Calculate RSD equivalent"]
    D --> E{"Currency is RSD?"}
    E -->|Yes| F["Rate = 1"]
    E -->|No| G["Request effective rate from SOAP service"]
    G --> H["Find most recent rate date at or before expense date"]
    H --> I["Normalize rate per currency unit"]
    I --> J["Convert and round amount"]
    F --> J
    J --> K{"User action"}
    K -->|Convert| L["Display conversion preview"]
    K -->|Save| M["Insert original and converted values"]
    M --> N[("SQL Server")]
    N --> O["Expense overview and category totals"]
```

### Exchange rate service

The ASMX service loads the XML exchange-rate data with schema validation, supports RSD as its base currency and selects the latest available rate day not later than the requested date.

| SOAP operation | Description |
| --- | --- |
| `GetAvailableCurrencies()` | Returns the currency codes in the rate list, including RSD. |
| `GetRate(currencyCode, date)` | Returns the effective rate, currency unit and rate date. |
| `Convert(amount, fromCurrency, toCurrency, date)` | Converts a positive amount between supported currencies using the applicable rates. |

The service uses `RatePerUnit = Rate / Unit`, which accounts for currencies quoted in units other than one. Conversion uses a rate rounded to six decimal places and rounds the final converted amount to two decimal places.

Illustrative example (not a live exchange rate):

```text
Original amount:     100.00 EUR
Example unit rate:   117.000000 RSD per EUR
Converted amount:    11,700.00 RSD
```

## Data model and reporting

The expense repository inserts the following fields in `dbo.Expense` and reads the reporting view `dbo.vw_ExpenseOverview`.

```mermaid
erDiagram
    USER ||--o{ EXPENSE : records
    CATEGORY ||--o{ EXPENSE : classifies
    CURRENCY ||--o{ EXPENSE : denominates
    EXPENSE {
        int ExpenseID
        int UserID
        int CategoryID
        string Description
        decimal Amount
        string CurrencyCode
        decimal ExchangeRate
        decimal AmountRSD
        date ExpenseDate
    }
```

*Conceptual relationships inferred from the domain model and lookup controls; exact database constraints depend on the installed database schema.*

The reporting repository uses a parameterized user ID and date range, then groups transactions by category and calculates the expense count and sum of converted RSD values. Keeping the original amount and the applied rate supports reproducible expense reporting.

## Tech stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Web | ASP.NET Web Forms, HTML, CSS |
| Runtime | .NET Framework 4.8 |
| Web service | ASMX SOAP |
| Data | SQL Server, ADO.NET, SQL |
| Exchange rates | XML, XSD, LINQ to XML |
| Development | Visual Studio, IIS Express, NuGet, Git |

## Repository structure

```text
ExpenseTracker/
├── ExpenseTracker.Data/
│   ├── CurrencyConverter.cs
│   ├── Expense.cs
│   ├── ExpenseRepository.cs
│   ├── ExpenseService.cs
│   ├── LookupRepositories.cs
│   └── ExchangeRateWS/
├── ExpenseTracker.Database/
│   ├── DatabaseConnection.cs
│   ├── SqlExecutor.cs
│   ├── SqlParam.cs
│   └── DataAccessException.cs
├── ExpenseTracker.ExchangeRates/
│   ├── App_Data/
│   │   ├── ExchangeRates.xml
│   │   └── ExchangeRates.xsd
│   └── ExchangeRateService.asmx
├── ExpenseTracker.Views/
├── ExpenseTracker.Web/
│   ├── AddExpense.aspx
│   ├── Expenses.aspx
│   ├── Content/site.css
│   └── Web.config
├── docs/screenshots/
├── ExpenseTracker.slnx
└── README.md
```

## Getting started

### Prerequisites

- Windows with a Visual Studio version supporting the `.slnx` format
- ASP.NET and web development workload
- .NET Framework 4.8 targeting pack
- SQL Server instance (or a compatible local SQL Server installation)
- An initialized Expense Tracker database, including its lookup tables and reporting view

### Installation

1. Clone the repository:

   ```powershell
   git clone https://github.com/Obscurestr/ExpenseTracker.git
   cd ExpenseTracker
   ```

2. Open `ExpenseTracker.slnx` in Visual Studio.
3. Restore NuGet packages and build the solution.
4. Initialize the SQL Server database using the original schema and seed data. The inspected repository does not include a verified database initialization script, so the database must be prepared separately. At minimum, the application needs its user, category, currency and expense data and the `dbo.vw_ExpenseOverview` view.
5. In `ExpenseTracker.Web/Web.config`, configure:
   - `ExpenseTrackerDB`: connection string for the SQL Server database.
   - `ExchangeRateServiceUrl`: actual local URL of `ExchangeRateService.asmx`.
6. In Visual Studio, configure multiple startup projects and start both `ExpenseTracker.ExchangeRates` and `ExpenseTracker.Web` with IIS Express.
7. Open `AddExpense.aspx` for expense entry or `Expenses.aspx` for reporting.

> Keep database credentials and secrets out of version control. The exchange-rate service uses the repository's local XML rate data, not a live currency feed.

## How to use

1. Select a user and expense category.
2. Enter a description, amount, currency and transaction date.
3. Click **Convert to RSD** to preview the result.
4. Click **Save expense** to store the transaction.
5. Open **Overview**, select a user and date range, and click **Show** to view the period total and category breakdown.

## Suggested verification

These are manual test scenarios, not a claim that automated tests have been executed.

| Scenario | Expected result |
| --- | --- |
| Record an RSD expense | The original and converted amounts match. |
| Convert a supported foreign currency | The result uses its effective date-specific unit rate. |
| Select a date without a matching entry | The service finds the latest preceding rate day, if available. |
| Enter an invalid amount or omit required fields | The application displays a validation error. |
| Select a user and date range | The report contains only the matching expenses. |
| Compare category sums with the period total | The sums reconcile to the displayed RSD total. |

## Future improvements

- Add interactive category and monthly-trend charts to the overview.
- Add CSV/Excel export.
- Add authentication and user-level authorization.
- Provide database initialization and seed scripts.
- Add automated unit and integration tests for data access and currency calculations.
- Integrate a periodically updated exchange-rate feed.

## Author

**Sara Trnjakov** — [GitHub](https://github.com/Obscurestr)

