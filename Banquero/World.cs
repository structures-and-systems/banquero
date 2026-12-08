using Banquero.Components;
using Banquero.Models;

namespace Banquero
{
    public sealed class World
    {
        public World(ComponentStore<Borrower> components, int randomSeed, SimulationControls controls)
        {
            Controls = controls;
            Entities = components.Components.Select(borrower => borrower.Id).ToArray();
            _components = components;
            _random = new Random(randomSeed);
        }
        public static BorrowerStatus GetStatus(double savings, double expenses)
        {
            if (expenses <= 0d || savings > (expenses * 6d))
            {
                return BorrowerStatus.Healthy;
            }
            return savings < expenses
                ? BorrowerStatus.Distressed
                : BorrowerStatus.Stressed;
        }

        public void AdvanceMonth()
        {
            foreach (var borrower in Borrowers)
            {
                if (borrower.Status == BorrowerStatus.Defaulted)
                {
                    continue;
                }
                ApplyMonthlyCycle(borrower);
            }
            Time++;
        }
        public void SetControls(SimulationControls _newControls)
        {
            Controls = _newControls;
            // Additional logic may follow
        }
        public IReadOnlyCollection<Borrower> Borrowers => _components.Components;
        public SimulationControls Controls { get; private set; }
        public int[] Entities { get; }
        public int Time { get; private set; }

        private void ApplyMonthlyCycle(Borrower borrower)
        {
            var stress = Controls.EconomicStress / 100d;
            var incomeVolatility = borrower.IncomeVolatility + (0.25d * stress);
            var incomeChange = (_random.NextDouble() * 2d - 1d) * incomeVolatility;
            var expenseChange = (_random.NextDouble() * 2d - 1d) * (0.04d + (0.08d * stress));

            borrower.Income = Math.Max(0d, borrower.BaseIncome * (1d + incomeChange));
            borrower.Expenses = Math.Max(0d, borrower.BaseExpenses * (1d + (0.15d * stress) + expenseChange));
            var monthlyInterest = borrower.Debt * (Controls.InterestRate / 100d / 12d);
            borrower.MonthlyPayment = monthlyInterest + (borrower.Debt * 0.02d);
            var availableAfterExpenses = borrower.Savings + borrower.Income - borrower.Expenses;
            if (availableAfterExpenses < borrower.MonthlyPayment)
            {
                borrower.Savings = Math.Max(0d, availableAfterExpenses);
                borrower.Debt += monthlyInterest;
                borrower.Status = BorrowerStatus.Defaulted;
                return;
            }
            borrower.Savings = availableAfterExpenses - borrower.MonthlyPayment;
            borrower.Debt = Math.Max(0d, borrower.Debt + monthlyInterest - (borrower.MonthlyPayment - monthlyInterest));
            borrower.Status = GetStatus(borrower.Savings, borrower.Expenses);
        }
        private readonly ComponentStore<Borrower> _components;
        private readonly Random _random;
    }
}
