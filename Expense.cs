namespace ExpenseTracker;

public record Expense(int Id, DateOnly Date, string Category, string Description, decimal Amount);