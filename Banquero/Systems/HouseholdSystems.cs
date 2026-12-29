namespace Banquero.Systems
{
  public sealed class HouseholdSystems
  {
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
        Household.Income += Increment + Household.Income;
      }
      else
      {
        Household.Income += Household.Income * Percentage;
      }
      return;
    }
  }
}