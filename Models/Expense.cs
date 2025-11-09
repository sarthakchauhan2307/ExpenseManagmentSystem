using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ExpenseManagmentSystem.Models;

public partial class Expense
{
    public int ExpenseId { get; set; }

    public DateTime ExpenseDate { get; set; }

    public int CategoryId { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public string? AttachmentPath { get; set; }

    public int UserId { get; set; }

    public DateTime Created { get; set; }

    public DateTime? Modified { get; set; }
    [JsonIgnore]

    public virtual Category? Category { get; set; } = null!;
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
