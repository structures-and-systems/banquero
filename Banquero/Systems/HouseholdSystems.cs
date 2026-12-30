using Banquero.Models;

namespace Banquero.Systems
{
  public sealed class HouseholdSystems(int _tierThreshold = 6, int _incomeFactor = 10)
  {
    public void Resolve(Household Household)
    {
      if (Household.Tier == Tier.Bankrupt) return;

      Household.Savings = Household.Income - Household.Expenses;
      if (Household.Savings < 0) Household.NegativeCycles++;

      if (Household.NegativeCycles > TierThreshold)
      {
        MoveTier(Household, Household.Tier--);
      }

      if (Household.Tier != Tier.Upper)
      {
        if (Household.Savings > (Household.Expenses * TierThreshold))
          MoveTier(Household, Household.Tier++);
      }
    }
    // 
    public static void MoveTier(Household Household, Tier NewTier)
    {
      Household.Tier = NewTier;
    }
    public static void UpdateIncome(Household Household, double Increment, double Percentage = 0.0)
    {
      if (Percentage == 0.0)
      {
        Household.Income += Increment + Household.Income;
      }
      else
      {
        Household.Income += Household.Income * Percentage;
      }
      return;
    }
    public static void UpdateExpenses(Household Household, double Increment, double Percentage = 0.0)
    {
      if (Percentage == 0.0)
      {
        Household.Expenses += Increment + Household.Expenses;
      }
      else
      {
        Household.Expenses += Household.Income * Percentage;
      }
      return;
    }
    // 
    public readonly int TierThreshold = _tierThreshold;
    public readonly int IncomeFactor = _incomeFactor;
  }
}