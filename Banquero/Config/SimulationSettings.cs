
namespace Banquero.Config
{
  public class WorldSettings
  {
    public WorldSettings()
    {

    }
    public int NumberOfEntities { get; init; }
    public int TotalCycles { get; init; }
  }
  public class HouseholdSettings
  {
    public HouseholdSettings()
    {
      // TODO
      IncomeIncreaseRange = [];
    }
    public int IncomeFactor { get; init; }
    public int TierCycle { get; init; }
    public double LifeStyleInflation { get; init; }
    public double[] IncomeIncreaseRange { get; init; }
  }
}