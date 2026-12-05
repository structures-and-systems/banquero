using Banquero.Components;
using Banquero.Models;

namespace Banquero.Simulation
{
    public static class BorrowerPopulation
    {
        public const int PopulationSize = 1_000;

        public static World CreateDefault()
        {
            const int seed = 41;
            var random = new Random(seed);
            var components = new ComponentStore<Borrower>();

            for (var id = 1; id <= PopulationSize; id++)
            {
                components.Add(CreateBorrower(id, random));
            }

            return new World(components, seed, new SimulationControls(8d, 10));
        }

        private static Borrower CreateBorrower(int id, Random random)
        {
            var archetype = id <= 400
                ? BorrowerArchetype.Stable
                : id <= 750
                    ? BorrowerArchetype.Stretched
                    : BorrowerArchetype.Risky;

            var (incomeMin, incomeMax, expenseRatioMin, expenseRatioMax, savingsMonthsMin, savingsMonthsMax, debtMin, debtMax, volatility) =
                archetype switch
                {
                    BorrowerArchetype.Stable => (3_000d, 6_500d, 0.55d, 0.72d, 8d, 15d, 2_000d, 14_000d, 0.04d),
                    BorrowerArchetype.Stretched => (2_000d, 5_000d, 0.72d, 0.94d, 1d, 3d, 8_000d, 25_000d, 0.08d),
                    _ => (1_500d, 4_000d, 0.82d, 1.05d, 0.1d, 0.8d, 12_000d, 35_000d, 0.12d)
                };

            var income = NextBetween(random, incomeMin, incomeMax);
            var expenses = income * NextBetween(random, expenseRatioMin, expenseRatioMax);
            var savings = expenses * NextBetween(random, savingsMonthsMin, savingsMonthsMax);
            var debt = NextBetween(random, debtMin, debtMax);

            return new Borrower
            {
                Id = id,
                BaseIncome = income,
                BaseExpenses = expenses,
                IncomeVolatility = volatility,
                Income = income,
                Expenses = expenses,
                Savings = savings,
                Debt = debt,
                MonthlyPayment = debt * (0.08d / 12d + 0.02d),
                Status = World.GetStatus(savings, expenses)
            };
        }

        private static double NextBetween(Random random, double minimum, double maximum) =>
            minimum + (random.NextDouble() * (maximum - minimum));

        private enum BorrowerArchetype
        {
            Stable,
            Stretched,
            Risky
        }
    }
}
