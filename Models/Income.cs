using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ExpenseManagmentSystem.Models;

public partial class Income
{
    public int IncomeId { get; set; }

    public DateTime IncomeDate { get; set; }

    public int CategoryId { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public int UserId { get; set; }

    public DateTime Created { get; set; }

    public DateTime? Modified { get; set; }
    [JsonIgnore]
    public virtual Category? Category { get; set; } = null!;
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
