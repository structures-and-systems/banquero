using Banquero.Config;
using Banquero.Models;

namespace Banquero.Systems
{
  public sealed class HouseholdSystems
  {
    public HouseholdSystems(HouseholdSettings _settings)
    {
      TierCycle = _settings.TierCycle;
      IncomeFactor = _settings.IncomeFactor;
    }
    public void Resolve(Household Household)
    {
      if (Household.Tier == Tier.Bankrupt) return;

      Household.Savings = Household.Income - Household.Expenses;
      if (Household.Savings < 0) Household.NegativeCycles++;

      if (Household.NegativeCycles > TierCycle)
      {
        MoveTier(Household, Household.Tier--);
      }

      if (Household.Tier != Tier.Upper)
      {
        if (Household.Savings > (Household.Expenses * TierCycle))
          MoveTier(Household, Household.Tier++);
      }
    }
    // 
    public static void MoveTier(Household Household, Tier NewTier)
    {
      Household.Tier = NewTier;
    }
    public static void UpdateIncome(Household Household, double Percentage, double Increment = 0.0)
    {
      if (Increment == 0.0)
      {
        Household.Income += Household.Income * Percentage;
      }
      else
      {
        Household.Income += Increment + Household.Income;
      }
      return;
    }
    public static void UpdateExpenses(Household Household, double Percentage, double Increment = 0.0)
    {
      if (Increment == 0.0)
      {
        Household.Expenses += Household.Income * Percentage;
      }
      else
      {
        Household.Expenses += Increment + Household.Expenses;
      }
      return;
    }
    // 
    public readonly int TierCycle;
    public readonly int IncomeFactor;
  }
}