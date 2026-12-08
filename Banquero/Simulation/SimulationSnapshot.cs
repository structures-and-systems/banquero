using Banquero.Models;

namespace Banquero.Simulation
{
    // Positional records with implicit "init-only" properties and deconstructors
    public sealed record SimulationSnapshot(
        int Month,
        SimulationControls Controls,
        SimulationMetrics Metrics,
        IReadOnlyList<BorrowerSnapshot> Borrowers);

    public sealed record SimulationMetrics(
        int Healthy,
        int Stressed,
        int Distressed,
        int Defaulted,
        double AverageSavings,
        double AverageDebt);

    public sealed record BorrowerSnapshot(
        int Id,
        double Income,
        double Expenses,
        double Savings,
        double Debt,
        double MonthlyPayment,
        BorrowerStatus Status);
}
