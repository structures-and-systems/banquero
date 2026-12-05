using Banquero.Components;
using Banquero.Models;

namespace Banquero
{
    public sealed class World
    {
        private readonly Random _random;

        public World(ComponentStore<Borrower> components, int randomSeed, SimulationControls controls)
        {
            Components = components;
            _random = new Random(randomSeed);
            Controls = controls;
            Entities = components.Components.Select(borrower => borrower.Id).ToArray();
        }

        public int[] Entities { get; }
        public int Time { get; private set; }
        public IReadOnlyCollection<Borrower> Borrowers => Components.Components;
        public SimulationControls Controls { get; private set; }

        private ComponentStore<Borrower> Components { get; }

        public void SetControls(SimulationControls controls)
        {
            Controls = controls;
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
    }
}
