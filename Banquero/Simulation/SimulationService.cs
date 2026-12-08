using Banquero.Models;

namespace Banquero.Simulation
{
    public sealed class SimulationService
    {
        public SimulationSnapshot GetSnapshot()
        {
            lock (_sync)
            {
                return CreateSnapshot();
            }
        }

        public SimulationSnapshot UpdateControls(SimulationControls controls)
        {
            lock (_sync)
            {
                _world.SetControls(controls);
                return CreateSnapshot();
            }
        }

        public SimulationSnapshot Advance(int months)
        {
            if (months is < 1 or > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(months));
            }

            lock (_sync)
            {
                for (var month = 0; month < months; month++)
                {
                    _world.AdvanceMonth();
                }

                return CreateSnapshot();
            }
        }

        public SimulationSnapshot Reset()
        {
            lock (_sync)
            {
                _world = BorrowerPopulation.CreateDefault();
                return CreateSnapshot();
            }
        }

        #region Private Methods
        private SimulationSnapshot CreateSnapshot()
        {
            var borrowers = _world.Borrowers
                .Select(borrower => new BorrowerSnapshot(
                    borrower.Id,
                    borrower.Income,
                    borrower.Expenses,
                    borrower.Savings,
                    borrower.Debt,
                    borrower.MonthlyPayment,
                    borrower.Status))
                .ToArray();

            var metrics = new SimulationMetrics(
                borrowers.Count(borrower => borrower.Status == BorrowerStatus.Healthy),
                borrowers.Count(borrower => borrower.Status == BorrowerStatus.Stressed),
                borrowers.Count(borrower => borrower.Status == BorrowerStatus.Distressed),
                borrowers.Count(borrower => borrower.Status == BorrowerStatus.Defaulted),
                borrowers.Average(borrower => borrower.Savings),
                borrowers.Average(borrower => borrower.Debt));

            return new SimulationSnapshot(_world.Time, _world.Controls, metrics, borrowers);
        }
        private readonly object _sync = new();
        private World _world = BorrowerPopulation.CreateDefault();
        #endregion
    }
}
