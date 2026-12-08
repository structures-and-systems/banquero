namespace Banquero.Models
{
    /// <summary>
    /// <i>Misnomer.</i>
    /// This was named as of it governs ALL controls - consider this as placeholder.
    /// <br/>
    /// <br/>
    /// Normal record syntax with EXPLICIT init-only properties
    /// I opted for this instead of the positional syntax for semantic expression. Besides this already contains a static method.
    /// </summary>
    public sealed record SimulationControls
    {
        public SimulationControls(double _interestRate, int _economicStress)
        {
            InterestRate = _interestRate;
            EconomicStress = _economicStress;
        }
        public static bool IsValid(SimulationControls controls) =>
            double.IsFinite(controls.InterestRate)
            && controls.InterestRate is >= 0d and <= 30d
            && controls.EconomicStress is >= 0 and <= 100;
        // Init-only - no re-assignment after construction
        public double InterestRate { get; init; }
        public int EconomicStress { get; init; }
    }
}
