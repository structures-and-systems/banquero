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

      Household.Savings += Household.Income - Household.Expenses;
      if (Household.Savings < 0) Household.NegativeCycles++;
      else Household.NegativeCycles = 0;

      if (Household.NegativeCycles > TierCycle)
      {
        Tier _newTier = Household.Tier - 1;
        MoveTier(Household, _newTier);
        return;
      }

      if (Household.Tier != Tier.Upper)
      {
        if (Household.Savings > (Household.Expenses * TierCycle))
        {
          Tier _newTier = Household.Tier + 1;
          MoveTier(Household, _newTier);
          return;
        }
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
        Household.Expenses += Household.Expenses * Percentage;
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