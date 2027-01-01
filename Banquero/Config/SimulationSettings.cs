
namespace Banquero.Config
{
  /// <summary>
  /// Implicitly created via configuration binding from <c>Main</c> hence
  /// the nullable warning suppression with its properties.
  /// <br/>
  /// Applies downstream.
  /// </summary>
  public class AppSettings
  {
    public WorldSettings World { get; init; } = null!;
    public HouseholdSettings Household { get; init; } = null!;
  }
  public class WorldSettings
  {
    public int NumberOfEntities { get; init; }
    public int TotalCycles { get; init; }
  }
  public class HouseholdSettings
  {
    public int IncomeFactor { get; init; }
    public int TierCycle { get; init; }
    public double LifeStyleInflation { get; init; }
    public double[] IncomeIncreaseRange { get; init; } = [];
  }
}