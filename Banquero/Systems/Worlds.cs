using Banquero.Components;
using Banquero.Models;

namespace Banquero.Systems
{
  public sealed class SimpleWorld
  {
    public SimpleWorld(int NumberOfEntities)
    {
      HouseholdEntities = new int[NumberOfEntities];
      HouseholdStore = new ComponentStore<Household>();
      InitHouseholds(NumberOfEntities);
    }
    public void Start()
    {

    }
    public void End()
    {

    }
    public void Step()
    {

    }

    private void InitHouseholds(int NumberOfEntities)
    {
      // Init household entities and store
      for (int i = 0; i < NumberOfEntities; i++)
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
    private readonly int[] HouseholdEntities;
    private readonly ComponentStore<Household> HouseholdStore;
  }
}