using System.Text.Json;

namespace ExpenseTracker;

/// <summary>Keeps the expenses in memory and saves them to a JSON file.</summary>
public class ExpenseStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _filePath;
    private readonly List<Expense> _expenses;

    public ExpenseStore(string filePath)
    {
        _filePath = filePath;
        _expenses = File.Exists(filePath)
            ? JsonSerializer.Deserialize<List<Expense>>(File.ReadAllText(filePath)) ?? []
            : [];
    }

    public IReadOnlyList<Expense> All => _expenses;

    public Expense Add(DateOnly date, string category, string description, decimal amount)
    {
        int nextId = _expenses.Count == 0 ? 1 : _expenses.Max(e => e.Id) + 1;
        var expense = new Expense(nextId, date, category, description, amount);
        _expenses.Add(expense);
        Save();
        return expense;
    }

    public bool Delete(int id)
    {
        bool removed = _expenses.RemoveAll(e => e.Id == id) > 0;
        if (removed)
        {
            Save();
        }

        return removed;
    }

    public IEnumerable<(string Category, decimal Total)> TotalsByCategory() =>
        _expenses
            .GroupBy(e => e.Category, StringComparer.OrdinalIgnoreCase)
            .Select(g => (Category: g.Key, Total: g.Sum(e => e.Amount)))
            .OrderByDescending(t => t.Total);

    private void Save() =>
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_expenses, JsonOptions));
}