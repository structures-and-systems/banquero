namespace Banquero.Models
{
    public sealed record SimulationControls(double InterestRate, int EconomicStress)
    {
        public static bool IsValid(SimulationControls controls) =>
            double.IsFinite(controls.InterestRate)
            && controls.InterestRate is >= 0d and <= 30d
            && controls.EconomicStress is >= 0 and <= 100;
    }
}
