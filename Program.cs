using System.Globalization;
using System.Text.Json;
using ExpenseTracker;

const string DataFile = "expenses.json";

ExpenseStore store;
try
{
    store = new ExpenseStore(DataFile);
}
catch (JsonException)
{
    Console.WriteLine($"{DataFile} is not valid JSON. Fix or delete it, then run again.");
    return;
}

Console.WriteLine("=== Expense Tracker ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Add expense");
    Console.WriteLine("2. List expenses");
    Console.WriteLine("3. Summary by category");
    Console.WriteLine("4. Delete expense");
    Console.WriteLine("5. Exit");

    switch (Prompt("Choose an option: "))
    {
        case "1":
            AddExpense();
            break;
        case "2":
            ListExpenses();
            break;
        case "3":
            ShowSummary();
            break;
        case "4":
            DeleteExpense();
            break;
        case "5" or null:
            Console.WriteLine("Goodbye!");
            return;
        default:
            Console.WriteLine("Please enter a number from 1 to 5.");
            break;
    }
}

void AddExpense()
{
    string? description = Prompt("Description: ");
    if (string.IsNullOrEmpty(description))
    {
        Console.WriteLine("Description is required.");
        return;
    }

    string? category = Prompt("Category (blank = General): ");
    if (string.IsNullOrEmpty(category))
    {
        category = "General";
    }

    string? amountText = Prompt("Amount: ");
    if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
    {
        Console.WriteLine("Amount must be a number greater than 0.");
        return;
    }

    Expense added = store.Add(DateOnly.FromDateTime(DateTime.Today), category, description, amount);
    Console.WriteLine($"Added expense #{added.Id}.");
}

void ListExpenses()
{
    if (store.All.Count == 0)
    {
        Console.WriteLine("No expenses yet.");
        return;
    }

    Console.WriteLine($"{"Id",-4} {"Date",-12} {"Category",-15} {"Description",-25} {"Amount",12}");
    foreach (Expense e in store.All)
    {
        Console.WriteLine($"{e.Id,-4} {e.Date,-12:yyyy-MM-dd} {e.Category,-15} {e.Description,-25} {Money(e.Amount),12}");
    }
}

void ShowSummary()
{
    foreach (var (category, total) in store.TotalsByCategory())
    {
        Console.WriteLine($"{category,-15} {Money(total),12}");
    }

    Console.WriteLine($"{"TOTAL",-15} {Money(store.All.Sum(e => e.Amount)),12}");
}

void DeleteExpense()
{
    if (!int.TryParse(Prompt("Id to delete: "), out int id))
    {
        Console.WriteLine("Id must be a whole number.");
        return;
    }

    Console.WriteLine(store.Delete(id) ? $"Deleted expense #{id}." : $"No expense with id {id}.");
}

static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

static string? Prompt(string message)
{
    Console.Write(message);
    return Console.ReadLine()?.Trim();
}