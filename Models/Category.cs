using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ExpenseManagmentSystem.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public bool IsExpense { get; set; }

    public bool IsIncome { get; set; }

    public int UserId { get; set; }

    public bool IsActive { get; set; }

    public DateTime Created { get; set; }
    [JsonIgnore]
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    [JsonIgnore]
    public virtual ICollection<Income> Incomes { get; set; } = new List<Income>();
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
