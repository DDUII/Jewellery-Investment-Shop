using System;
using System.Collections.Generic;

namespace Assignment.Models;

public partial class Repayment
{
    public int TransactionId { get; set; }

    public int PawnId { get; set; }

    public string? AmountPaid { get; set; }

    public DateTime? PaidDate { get; set; }
}
