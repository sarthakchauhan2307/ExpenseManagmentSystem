using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ExpenseManagmentSystem.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string EmailAddress { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? MobileNo { get; set; }

    public DateTime Created { get; set; }

    public DateTime? Modified { get; set; }
    [JsonIgnore]
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
    [JsonIgnore]
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    [JsonIgnore]
    public virtual ICollection<Income> Incomes { get; set; } = new List<Income>();
}
