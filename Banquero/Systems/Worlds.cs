using Banquero.Components;
using Banquero.Models;

namespace Banquero.Systems
{
  public sealed class SimpleWorld
  {
    public int[] HouseholdEntities;
    public ComponentStore<Household> HouseholdStore;
    public SimpleWorld(int InitEntities)
    {
      HouseholdEntities = new int[InitEntities];
      HouseholdStore = new ComponentStore<Household>();
      InitHouseholds(InitEntities);
    }
    public void MoveTier(Household Household, Tier NewTier)
    {
      Household.Tier = NewTier;
    }
    public void UpdateIncome(Household Household, double Increment, double Percentage = 0.0)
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
    public void UpdateExpenses(Household Household, double Increment, double Percentage = 0.0)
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

    private void InitHouseholds(int _initEntities)
    {
      // Init household entities and store
      for (int i = 0; i < _initEntities; i++)
      {
        HouseholdEntities[i] = i;
        HouseholdStore.Add(new Household(i));
      }

      foreach (int _id in HouseholdEntities)
      {
        Household _h = HouseholdStore.GetById(_id);
        Console.WriteLine($"Household {_h.Id} initialised.");
        Console.WriteLine($"Income: {_h.Income}");
        Console.WriteLine($"Expenses: {_h.Expenses}");
        Console.WriteLine($"Savings: {_h.Savings}");
      }
    }
  }
}