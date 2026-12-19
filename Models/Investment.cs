using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Models
{
    public class Investment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Investment Type is required.")]
        public string? InvestmentType { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Initial Deposit is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Initial Deposit must be a positive number.")]
        public decimal InitialDeposit { get; set; }

        [Required(ErrorMessage = "Regular Deposit is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Regular Deposit must be a positive number.")]
        public decimal RegularDeposit { get; set; }

        public DepositFrequency DepositFrequency { get; set; }

        public CompoundFrequency CompoundFrequency { get; set; }

        [Required(ErrorMessage = "Number of Years is required.")]
        [Range(1, 50, ErrorMessage = "Number of Years must be between 1 and 50.")]
        public int NumberOfYears { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Annual Interest Rate must be a positive number.")]
        public double AnnualInterestRate { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start Date is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }    }
}
