using System;
using System.Collections.Generic;

namespace Assignment.Models;

public partial class AllPawn
{
    public int PawnId { get; set; }

    public string? Email { get; set; }

    public string? ItemName { get; set; }

    public string? Category { get; set; }

    public string? Status { get; set; }

    public string? OfferAmount { get; set; }

    public string? InterestRate { get; set; }

    public string? DurationMonth { get; set; }

    public string? TotalAmount { get; set; }

    public DateTime? LastModified { get; set; }
}
