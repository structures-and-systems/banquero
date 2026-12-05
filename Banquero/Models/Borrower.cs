using Banquero.Components;

namespace Banquero.Models
{
    public sealed class Borrower : IComponent
    {
        public required int Id { get; init; }
        public required double BaseIncome { get; init; }
        public required double BaseExpenses { get; init; }
        public required double IncomeVolatility { get; init; }
        public required double Income { get; set; }
        public required double Expenses { get; set; }
        public required double Savings { get; set; }
        public required double Debt { get; set; }
        public required double MonthlyPayment { get; set; }
        public required BorrowerStatus Status { get; set; }
    }
    public enum BorrowerStatus
    {
        Healthy,
        Stressed,
        Distressed,
        Defaulted
    }
}
