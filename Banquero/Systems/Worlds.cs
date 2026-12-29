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
      // Init household entities and store
      for (int i = 0; i < InitEntities; i++)
      {
        HouseholdEntities[i] = i;
        HouseholdStore.Add(new Household(i));
      }

      foreach (int _id in HouseholdEntities)
      {
        Household _h = HouseholdStore.Get(_id);
        Console.WriteLine($"Household {_h.Id} initialised.");
        Console.WriteLine($"Income: {_h.Income}");
        Console.WriteLine($"Expenses: {_h.Expenses}");
        Console.WriteLine($"Savings: {_h.Savings}");
      }
    }

    public void MoveTier(Household Household)
    {

    }
  }
}