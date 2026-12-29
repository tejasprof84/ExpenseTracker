# Expense Tracker

A C# console app for recording daily expenses and seeing where the money goes. It has a small, layered design, saves data as JSON and uses no external packages.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![Console app](https://img.shields.io/badge/type-console%20app-555555)

## Features

- Add, list and delete expenses
- See totals by category, highest first
- Categories ignore upper and lower case, so `Food` and `food` are counted together
- Checks all input, and explains the problem if the data file is damaged
- Data is kept between runs

## Architecture

```mermaid
flowchart LR
    User["User"] <-->|"menu"| P["Program.cs: input, validation, output"]
    P -->|"add, delete, totals"| S["ExpenseStore: logic and storage"]
    S --> E["Expense: immutable record"]
    S <-->|"System.Text.Json"| F[("expenses.json")]
```

| File | Responsibility |
|---|---|
| `Program.cs` | Shows the menu, checks input and prints results |
| `ExpenseStore.cs` | Adds, deletes and totals expenses, and loads and saves the file |
| `Expense.cs` | The data for one expense |

`ExpenseStore` never reads from or writes to the console, so the same class could be reused behind a web API or tested on its own.

## Design decisions

| Decision | Reason |
|---|---|
| `decimal` for amounts | Avoids the rounding errors of `double` with money |
| `record` for an expense | Short, immutable and compared by value |
| `DateOnly` for the date | An expense has a day, not a time |
| JSON file instead of a database | Enough for one user, and easy to read and back up |
| Save after every change | Nothing is lost if the window is closed |

## Example

```
Id   Date         Category        Description                     Amount
1    2026-12-29   Food            Lunch                           120.50
2    2026-12-29   Travel          Bus                              40.00
3    2026-12-29   food            Tea                              10.00

Food                  130.50
Travel                 40.00
TOTAL                 170.50
```

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later.

```
git clone https://github.com/tejasprof84/ExpenseTracker.git
cd ExpenseTracker
dotnet run
```

Expenses are saved to `expenses.json` in the folder you run it from.

## C# features used

Records, LINQ (`GroupBy`, `Sum`, `OrderByDescending`), tuples, switch patterns, collection expressions, nullable reference types and `System.Text.Json`.

## Possible next steps

- Filter by month and edit existing expenses
- Unit tests for `ExpenseStore`
- Export to CSV