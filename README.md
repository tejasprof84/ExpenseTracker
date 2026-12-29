# Expense Tracker

A small C# console app for recording daily expenses. Data is saved to `expenses.json` in the folder you run it from.

## Features

- Add, list and delete expenses
- See totals by category
- Input validation
- Data is kept between runs

## Run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later.

```
dotnet run
```

## Files

| File | Purpose |
|---|---|
| `Program.cs` | Menu and user input |
| `ExpenseStore.cs` | Add, delete, totals, load and save |
| `Expense.cs` | The expense record |